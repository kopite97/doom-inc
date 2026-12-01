using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Localization.Settings;
namespace DoomInc.Prototype
{
    public sealed class PrototypeLaboratoryEntry : MonoBehaviour
    {
        [SerializeField] private PrototypeMapDefinition mapDefinition;
        [SerializeField] private NaturalObjectDefinition[] naturalDefinitions;
        [SerializeField] private PrototypeCreatureView creaturePrefab;
        [SerializeField] private PrototypeFacilityView facilityPrefab;
        [SerializeField] private NaturalObjectView naturalPrefab;
        [SerializeField] private PrototypeMapView mapView;
        [SerializeField] private WorldCameraInput cameraInput;
        [SerializeField] private WorldSelectionInput selectionInput;
        [SerializeField] private WorldSelectionView selectionView;
        [SerializeField] private WorldHudView hud;
        [SerializeField] private Transform entityRoot;
        private readonly Dictionary<long, PrototypeCreatureView> creatureViews = new Dictionary<long, PrototypeCreatureView>();
        private readonly Dictionary<long, PrototypeFacilityView> facilityViews = new Dictionary<long, PrototypeFacilityView>();
        private readonly Dictionary<long, NaturalObjectView> naturalViews = new Dictionary<long, NaturalObjectView>();
        [SerializeField] private PortableCultivationDefinition cultivationDefinition;
        [SerializeField] private PrototypeCharacterView protagonistPrefab, assistantPrefab;
        [SerializeField] private PrototypeItemView groundItemPrefab;
        [SerializeField] private FirstCultivationView firstCultivationView;
        private readonly Dictionary<long, PrototypeCharacterView> characterViews = new Dictionary<long, PrototypeCharacterView>();
        private readonly Dictionary<long, PrototypeItemView> itemViews = new Dictionary<long, PrototypeItemView>();
        public FirstCultivationView FirstView => firstCultivationView;
        public int CharacterViewCount => characterViews.Count;
        private readonly List<long> removed = new List<long>();
        private PrototypeSessionManager sessions;
        private PrototypeDefinitionCatalog catalog;
        private PrototypeSaveStore store;
        private PrototypeSaveManager saves;
        private WorldUpdateManager world;
        private long shownVersion = -1;
        private DateTimeOffset recoveryTimestamp;
        private float frameSeconds;
        private Action captureBoundary;
        private Action<float> present;
        public PrototypeSession Session => sessions?.Current;
        public long SelectedId { get; private set; }
        public bool Ready { get; private set; }
        public string InitializationError { get; private set; }
        public string SaveRootOverride { get; set; }
        public Func<bool> AdditionalInputBlocked { get; set; }
        public int CreatureViewCount => creatureViews.Count;
        public WorldHudView Hud => hud;
        public Camera Camera => cameraInput.Camera;
        public WorldSelectionInput SelectionInput => selectionInput;
        public PrototypeSaveManager Saves => saves;
        private void OnEnable() { StartCoroutine(InitializeRoutine()); }
        private IEnumerator InitializeRoutine()
        {
            Ready = false; InitializationError = null;
            yield return LocalizationSettings.InitializationOperation;
            yield return LocalizationSettings.StringDatabase.GetTableAsync("PrototypeWorld");
            try { Initialize(); }
            catch (Exception error) { InitializationError = error.Message; sessions?.Dispose(); ClearViews(); if (hud != null) hud.ShowInitializationFailure(RetryInitialization); Debug.LogException(error, this); }
        }
        public void RetryInitialization() { if (!Ready) { StopAllCoroutines(); StartCoroutine(InitializeRoutine()); } }
        private void Initialize()
        {
            creaturePrefab.ValidateBindings(); facilityPrefab.ValidateBindings();
            if (mapView == null || naturalPrefab == null || cameraInput == null || selectionInput == null || selectionView == null || hud == null || entityRoot == null) throw new InvalidOperationException("Missing world references.");
            catalog = new PrototypeDefinitionCatalog(mapDefinition, new[] { creaturePrefab.Definition }, new[] { facilityPrefab.Definition }, naturalDefinitions, cultivationDefinition);
            sessions?.Dispose(); if (sessions == null) sessions = new PrototypeSessionManager(); StartNewSession();
            string root = SaveRootOverride;
            if (string.IsNullOrEmpty(root))
            {
#if UNITY_EDITOR
                root = Path.GetFullPath(Path.Combine(Application.dataPath, "../Temp/PLAN-047-Saves/Interactive"));
#else
                root = Path.Combine(Application.persistentDataPath, "PrototypeSaves");
#endif
            }
            store = new PrototypeSaveStore(root, catalog); saves = new PrototypeSaveManager(sessions, store);
            captureBoundary = CaptureBoundary; present = Present;
            BindSession(); Ready = true;
        }
        private void BindSession()
        {
            ClearViews(); SelectedId = 0; shownVersion = -1; world = new WorldUpdateManager(Session);
            mapView.Build(Session.Map, catalog.Map); cameraInput.ResetPosition(Session.Map); SyncViews(); hud.Recovery.Close(); hud.Bind(this); if (cultivationDefinition != null) firstCultivationView.Bind(this);
        }
        private void StartNewSession()
        {
            if (cultivationDefinition == null) sessions.New(catalog);
            else
            {
                if (protagonistPrefab == null || assistantPrefab == null || groundItemPrefab == null || firstCultivationView == null) throw new InvalidOperationException("Missing first cultivation views.");
                sessions.New(catalog, PrototypeStartRequest.FromDefinition(cultivationDefinition, PrototypeTutorialSettings.Enabled, (uint)(Guid.NewGuid().GetHashCode() | 1)));
            }
        }
        public void NewSession() { StartNewSession(); BindSession(); }
        public void Select(long id) { SelectedId = Session.Map.Find(id) == null ? 0 : id; hud.Refresh(); }
        public void Save() { if (!Ready) return; hud.Notify(saves.Save() ? "world.save_success" : "world.save_failed"); }
        public void Load()
        {
            if (!Ready) return;
            try { var snapshot = store.Load(Session.RunId, false, out _); sessions.Restore(catalog, snapshot); BindSession(); hud.Notify("world.load_success"); }
            catch (NotSupportedException) { hud.Notify("world.incompatible"); }
            catch (Exception error)
            {
                Debug.LogWarning("Prototype load: " + error.Message, this); hud.Notify("world.load_failed");
                try { store.Load(Session.RunId, true, out recoveryTimestamp); hud.OfferRecovery(recoveryTimestamp, ConfirmRecovery); }
                catch (Exception backupError) { Debug.LogWarning("Prototype backup unavailable: " + backupError.Message, this); }
            }
        }
        public void ConfirmRecovery()
        {
            try { var snapshot = store.Recover(Session.RunId, recoveryTimestamp); sessions.Restore(catalog, snapshot); BindSession(); hud.Notify("world.load_success"); }
            catch (Exception error) { Debug.LogWarning("Prototype recovery: " + error.Message, this); hud.Notify("world.load_failed"); }
        }
        public void Advance(float seconds)
        {
            if (!Ready || Session == null) return;
            bool blocked = Session.Dialogue.Current != null || hud.Recovery.Visible || selectionInput.PointerBlocked() || (AdditionalInputBlocked?.Invoke() ?? false);
            cameraInput.Process(seconds, Session.Map, blocked); selectionInput.Process(this, cameraInput.Camera, blocked);
            frameSeconds = seconds; world.Tick(seconds, captureBoundary, present);
            hud.Advance(seconds);
        }
        private void Present(float seconds)
        {
            mapView.RefreshTerrain(Session.Map);
            if (shownVersion != Session.Map.EntityVersion) SyncViews();
            foreach (var state in Session.Creatures.States)
                if (creatureViews.TryGetValue(state.Id, out var view)) { if (view.isActiveAndEnabled && view.State != state) view.Bind(state); view.Present(Session.Creatures.DisplayPosition(state.Id), seconds); }
            foreach (var state in Session.Characters.States)
                if (characterViews.TryGetValue(state.Id, out var view)) { if (view.State != state) view.Bind(state); view.Present(Session.Characters.DisplayPosition(state.Id), Session.GameSeconds, state.Work != null && Session.Progress.HighlightAssistant && Session.Cycle == null); }
            firstCultivationView?.Present();
            var selected = Session.Map.Find(SelectedId);
            if (selected == null) SelectedId = 0;
            selectionView.Show(selected, selected == null ? Vector2.zero : selected.Kind == SpatialKind.Creature ? Session.Creatures.DisplayPosition(selected.Id) : selected.Kind == SpatialKind.Character ? Session.Characters.DisplayPosition(selected.Id) : selected.Center);
        }
        private void CaptureBoundary() => saves.Tick(frameSeconds);
        private void SyncViews()
        {
            RemoveMissing(creatureViews); RemoveMissing(facilityViews); RemoveMissing(naturalViews); RemoveMissing(characterViews);
            foreach (var s in Session.Creatures.States) if (!creatureViews.ContainsKey(s.Id)) { var v = Instantiate(creaturePrefab, entityRoot); v.Bind(s); v.Present(Session.Map.Find(s.Id).Center, 0); creatureViews.Add(s.Id, v); }
            foreach (var s in Session.Facilities.States) if (!facilityViews.ContainsKey(s.Id)) { var v = Instantiate(facilityPrefab, entityRoot); v.Bind(s); v.transform.position = Session.Map.Find(s.Id).Center; v.FramePlayer.SetPaused(true); facilityViews.Add(s.Id, v); }
            foreach (var s in Session.Naturals) if (!naturalViews.ContainsKey(s.Id)) { var v = Instantiate(naturalPrefab, entityRoot); v.Bind(s, Session.Map.Find(s.Id).Center); naturalViews.Add(s.Id, v); }
            foreach (var state in Session.Characters.States) if (!characterViews.ContainsKey(state.Id)) { var v = Instantiate(state.Definition.Role == CharacterRole.Assistant ? assistantPrefab : protagonistPrefab, entityRoot); v.Bind(state); v.Present(Session.Map.Find(state.Id).Center, Session.GameSeconds, false); characterViews.Add(state.Id, v); }
            foreach (var state in Session.Items.States) if (state.Location == PrototypeItemLocation.Ground && !itemViews.ContainsKey(state.Id)) { var v = Instantiate(groundItemPrefab, entityRoot); v.Bind(state, catalog.Cultivation.Wood.DefinitionId); itemViews.Add(state.Id,v); }
            shownVersion = Session.Map.EntityVersion;
        }
        private void RemoveMissing<T>(Dictionary<long, T> views) where T : Component
        {
            removed.Clear(); foreach (var pair in views) if (Session.Map.Find(pair.Key) == null) removed.Add(pair.Key);
            foreach (long id in removed) { views[id].gameObject.SetActive(false); Destroy(views[id].gameObject); views.Remove(id); }
        }
        private void ClearViews()
        {
            foreach (var view in creatureViews.Values) if (view != null) { view.gameObject.SetActive(false); Destroy(view.gameObject); }
            foreach (var view in facilityViews.Values) if (view != null) { view.gameObject.SetActive(false); Destroy(view.gameObject); }
            foreach (var view in naturalViews.Values) if (view != null) { view.gameObject.SetActive(false); Destroy(view.gameObject); }
            foreach (var view in characterViews.Values) if (view != null) { view.gameObject.SetActive(false); Destroy(view.gameObject); }
            foreach (var view in itemViews.Values) if (view != null) { view.gameObject.SetActive(false); Destroy(view.gameObject); }
            characterViews.Clear(); itemViews.Clear();
            creatureViews.Clear(); facilityViews.Clear(); naturalViews.Clear();
        }
        private void OnDisable() { Ready = false; StopAllCoroutines(); sessions?.Dispose(); ClearViews(); SelectedId = 0; }
    }
}
