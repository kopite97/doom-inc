using System.Collections;
using UnityEngine;
namespace DoomInc.Prototype.Diagnostics
{
    public sealed class WorldFoundationPreview : MonoBehaviour
    {
        [SerializeField] private PrototypeLaboratoryEntry entry;
        private long creature;
        private string report = "", goalX = "113", goalY = "124";
        private LineRenderer queryRing;
        private readonly System.Collections.Generic.List<long> query = new System.Collections.Generic.List<long>();
        public bool ShowControls { get; set; } = true;
        private IEnumerator Start() { entry.AdditionalInputBlocked = PointerOverControls; while (!entry.Ready && entry.InitializationError == null) yield return null; if (entry.Ready) Seed(); }
        private bool PointerOverControls()
        { var mouse = UnityEngine.InputSystem.Mouse.current; if (!ShowControls || mouse == null) return false; var p = mouse.position.ReadValue(); return new Rect(16, 155, 300, 290).Contains(new Vector2(p.x, Screen.height - p.y)); }
        public void Seed()
        {
            var s = entry.Session;
            creature = s.AddCreature("mint-creature", new MapCell(125, 125)); s.AddCreature("mint-creature", new MapCell(127, 126));
            s.AddFacility("cultivation-facility", new RectInt(120, 123, 2, 2)); entry.Select(creature);
        }
        public void Move() { if (entry.Session.Creatures.Find(creature) != null) entry.Session.Creatures.RequestMove(creature, new MapCell(113, 124)); }
        public void MoveTo(MapCell goal) { entry.Session.Creatures.RequestMove(creature, goal); }
        public void AddFacility() { entry.Session.AddFacility("cultivation-facility", new RectInt(116, 120, 2, 2)); }
        public void ToggleObstacle() { var cell = new MapCell(119, 125); entry.Session.Commands.SetTerrain(cell, !entry.Session.Map.IsTerrainBlocked(cell)); }
        public void QueryNearby()
        {
            var center = new Vector2(125.5f, 125.5f); entry.Session.Map.Index.QueryCircle(center, 12, query);
            report = $"Within 12 cells: {query.Count}; candidates: {entry.Session.Map.Index.LastCandidateCount}";
            if (queryRing == null) { var go = new GameObject("DiagnosticQueryRange"); go.transform.SetParent(transform, false); queryRing = go.AddComponent<LineRenderer>(); queryRing.material = new Material(Shader.Find("Sprites/Default")); queryRing.startColor = queryRing.endColor = Color.cyan; queryRing.startWidth = queryRing.endWidth = .05f; queryRing.sortingOrder = 99; }
            queryRing.positionCount = 49;
            for (int i = 0; i <= 48; i++) { float a = i * Mathf.PI * 2 / 48; queryRing.SetPosition(i, center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 12); }
        }
        private void Attempt(System.Action command) { try { command(); } catch (System.Exception error) { report = error.Message; } }
        private void OnDestroy() { if (entry != null) entry.AdditionalInputBlocked = null; if (queryRing != null) Destroy(queryRing.sharedMaterial); }
        private void OnGUI()
        {
            if (!ShowControls || !entry.Ready) return;
            GUILayout.BeginArea(new Rect(16, 155, 300, 290), GUI.skin.box);
            GUILayout.Label("PLAN-046 / diagnostics only");
            GUILayout.BeginHorizontal(); goalX = GUILayout.TextField(goalX); goalY = GUILayout.TextField(goalY); GUILayout.EndHorizontal();
            if (GUILayout.Button("Move sample to cell")) Attempt(() => MoveTo(new MapCell(int.Parse(goalX), int.Parse(goalY))));
            if (GUILayout.Button("Add facility (116, 120)")) Attempt(AddFacility);
            if (GUILayout.Button("Toggle obstacle (119, 125)")) Attempt(ToggleObstacle);
            if (GUILayout.Button("Remove selected entity")) Attempt(() => entry.Session.Remove(entry.SelectedId));
            if (GUILayout.Button("Query radius 12")) QueryNearby();
            if (GUILayout.Button("New isolated run")) { entry.NewSession(); Seed(); }
            GUILayout.Label($"Path work: {entry.Session.Paths.LastWork}/256"); GUILayout.Label(report); GUILayout.EndArea();
        }
    }
}
