using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
namespace DoomInc.Prototype
{
    public sealed class WorldSelectionInput : MonoBehaviour
    {
        private readonly List<RaycastResult> hits = new List<RaycastResult>();
        private readonly List<long> candidates = new List<long>();
        private PointerEventData pointer;
        private EventSystem eventSystem;
        public bool PointerBlocked()
        {
            if (EventSystem.current == null || Mouse.current == null) return false;
            if (pointer == null || eventSystem != EventSystem.current) { eventSystem = EventSystem.current; pointer = new PointerEventData(eventSystem); }
            pointer.position = Mouse.current.position.ReadValue(); hits.Clear(); EventSystem.current.RaycastAll(pointer, hits); return hits.Count != 0;
        }
        public long SelectAt(PrototypeSession session, Vector2 world, bool blocked)
        {
            if (blocked) return -1;
            session.Map.Index.QueryCircle(world, 2, candidates);
            SpatialEntry best = null; float distance = float.PositiveInfinity;
            foreach (long id in candidates) { var e = session.Map.Find(id); float d = e.Kind == SpatialKind.Creature ? (session.Creatures.DisplayPosition(id) - world).sqrMagnitude : UniformSpatialGrid.DistanceSquared(e, world); if (d > .55f * .55f) continue; if (d < distance || (d == distance && (best == null || e.Id < best.Id))) { best = e; distance = d; } }
            return best?.Id ?? 0;
        }
        public void Process(PrototypeLaboratoryEntry entry, Camera camera, bool blocked)
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) { long id = SelectAt(entry.Session, camera.ScreenToWorldPoint(Mouse.current.position.ReadValue()), blocked); if (id >= 0) entry.Select(id); }
        }
    }
}
