using System;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;
namespace DoomInc.Prototype
{
    public sealed class WorldHudView : MonoBehaviour
    {
        [SerializeField] private TMP_Text title, clock, selection, notification, instructions;
        [SerializeField] private Button pause, save, load;
        [SerializeField] private SaveRecoveryView recovery;
        private PrototypeLaboratoryEntry entry;
        private string notificationKey;
        private DateTimeOffset recoveryTime;
        private bool recoveryOffered;
        private float elapsed;
        private Action retryInitialization;
        public SaveRecoveryView Recovery => recovery;
        public void Bind(PrototypeLaboratoryEntry owner)
        {
            notificationKey = null; notification.text = ""; recoveryOffered = false; elapsed = 0;
            entry = owner; pause.onClick.RemoveAllListeners(); save.onClick.RemoveAllListeners(); load.onClick.RemoveAllListeners();
            retryInitialization = null; pause.interactable = save.interactable = load.interactable = true;
            pause.onClick.AddListener(() => { entry.Session.Paused = !entry.Session.Paused; Refresh(); }); save.onClick.AddListener(entry.Save); load.onClick.AddListener(entry.Load);
            LocalizationSettings.SelectedLocaleChanged -= OnLocale; LocalizationSettings.SelectedLocaleChanged += OnLocale;
            Refresh();
        }
        private void OnDisable() { LocalizationSettings.SelectedLocaleChanged -= OnLocale; }
        private void OnLocale(Locale locale) { if (retryInitialization != null) { ShowInitializationFailure(retryInitialization); return; } Refresh(); if (recoveryOffered && recovery.Visible) OfferRecovery(recoveryTime, entry.ConfirmRecovery); }
        public void ShowInitializationFailure(Action retry)
        {
            retryInitialization = retry; pause.interactable = save.interactable = false; load.interactable = true;
            title.text = Text("world.title"); notification.text = Text("world.initialize_failed");
            load.GetComponentInChildren<TMP_Text>().text = Text("world.retry"); load.onClick.RemoveAllListeners(); load.onClick.AddListener(() => retryInitialization?.Invoke());
            LocalizationSettings.SelectedLocaleChanged -= OnLocale; LocalizationSettings.SelectedLocaleChanged += OnLocale;
        }
        public static string Text(string key, params object[] args) => LocalizationSettings.StringDatabase.GetLocalizedString("PrototypeWorld", key, args);
        public void Notify(string key) { notificationKey = key; notification.text = Text(key); }
        public void OfferRecovery(DateTimeOffset timestamp, Action action)
        {
            recoveryOffered = true; recoveryTime = timestamp;
            recovery.SetLabels(Text("world.recover"), Text("world.cancel"));
            var culture = System.Globalization.CultureInfo.GetCultureInfo(LocalizationSettings.SelectedLocale.Identifier.Code);
            recovery.Show(Text("world.recovery_prompt", new { timestamp = timestamp.ToLocalTime().ToString("g", culture) }), action);
        }
        public void Advance(float seconds) { elapsed += seconds; if (elapsed >= .1f) { elapsed = 0; Refresh(); } }
        public void Refresh()
        {
            if (entry == null || entry.Session == null) return;
            var s = entry.Session;
            title.text = Text("world.title"); instructions.text = Text("world.instructions");
            clock.text = Text(s.SimulationPaused ? "world.clock_paused" : "world.clock", new { seconds = (long)s.GameSeconds });
            pause.GetComponentInChildren<TMP_Text>().text = Text(s.Paused ? "world.resume" : "world.pause");
            save.GetComponentInChildren<TMP_Text>().text = Text("world.save"); load.GetComponentInChildren<TMP_Text>().text = Text("world.load");
            var entity = s.Map.Find(entry.SelectedId);
            if (entity == null) selection.text = Text("world.selection_empty");
            else
            {
                var creature = s.Creatures.Find(entity.Id); var facility = s.Facilities.Find(entity.Id);
                string kind = Text(entity.Kind == SpatialKind.Creature ? "world.kind_creature" : entity.Kind == SpatialKind.Facility ? "world.kind_facility" : entity.Kind == SpatialKind.Character ? "first.character" : "world.kind_natural");
                selection.text = Text("world.selection", new { kind, id = entity.Id, x = entity.Cell.X, y = entity.Cell.Y });
                if (creature != null) selection.text += "\n" + Text("world.creature_state", new { health = creature.CurrentHealth, state = Text(StatusKey(creature.Movement.Status)) });
                if (facility != null) selection.text += "\n" + Text("world.facility_state", new { durability = facility.CurrentDurability });
            }
            if (notificationKey != null) notification.text = Text(notificationKey);
        }
        private static string StatusKey(MovementStatus status)
        {
            switch (status)
            {
                case MovementStatus.WaitingForPath: return "world.waiting";
                case MovementStatus.Searching: return "world.searching";
                case MovementStatus.Moving: return "world.moving";
                case MovementStatus.Arrived: return "world.arrived";
                case MovementStatus.Unreachable: return "world.unreachable";
                case MovementStatus.Cancelled: return "world.cancelled";
                default: return "world.idle";
            }
        }
    }
}
