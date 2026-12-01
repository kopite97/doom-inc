using System;
using System.Collections.Generic;
using UnityEngine;
namespace DoomInc.Prototype
{
    public sealed class CharacterManager
    {
        private readonly Dictionary<long, CharacterRuntimeState> states = new Dictionary<long, CharacterRuntimeState>();
        private readonly List<CharacterRuntimeState> iteration = new List<CharacterRuntimeState>();
        private readonly PrototypeSession session;
        private readonly MovementProcessor movement;
        private double wanderSeconds;
        public IEnumerable<CharacterRuntimeState> States => states.Values;
        public int Count => states.Count;
        public CharacterManager(PrototypeSession session)
        { this.session = session; movement = new MovementProcessor(session.Map, session.Commands, session.Paths); }
        public CharacterRuntimeState Find(long id) => states.TryGetValue(id, out var state) ? state : null;
        public CharacterRuntimeState FindRole(CharacterRole role)
        { foreach (var s in states.Values) if (s.Definition.Role == role) return s; return null; }
        public void Add(CharacterRuntimeState state, MapCell cell)
        {
            if (state == null || states.ContainsKey(state.Id) || FindRole(state.Definition.Role) != null) throw new ArgumentException("Duplicate character.");
            session.Commands.Add(new SpatialEntry(state.Id, SpatialKind.Character, new RectInt(cell.X, cell.Y, 1, 1), false)); states.Add(state.Id, state);
        }
        public void Remove(long id)
        { var s = Find(id); if (s == null) return; movement.Cancel(id, s.Movement); session.Commands.Remove(id); states.Remove(id); }
        public void RequestMove(long id, MapCell goal, long target = 0)
        { var s = Find(id) ?? throw new ArgumentException("Missing character."); movement.Request(id, s.Movement, goal, target); }
        public void RestoreIntent(long id, MovementStatus status, bool hasGoal, MapCell goal, long target)
        { movement.Restore(id, Find(id).Movement, status, hasGoal, goal, target); }
        public void Cancel(long id) { var s = Find(id); if (s != null) movement.Cancel(id, s.Movement); }
        public Vector2 DisplayPosition(long id) => movement.Display(id, Find(id).Movement);
        public bool Protects(RectInt area)
        { foreach (var s in states.Values) if (movement.Protects(s.Id, s.Movement, area)) return true; return false; }
        public void Tick(double seconds)
        {
            if (session.Disposed) return;
            wanderSeconds -= seconds;
            iteration.Clear(); iteration.AddRange(states.Values);
            foreach (var s in iteration)
            {
                if (Find(s.Id) != s) continue;
                if (s.Health.Current == 0) { Cancel(s.Id); continue; }
                if (s.Definition.Role == CharacterRole.Protagonist && wanderSeconds <= 0 && !s.Movement.HasGoal)
                {
                    var area = session.Catalog.Map.Clearing;
                    var goal = new MapCell(area.x + (int)(session.AmbientRandom.NextUnit() * area.width), area.y + (int)(session.AmbientRandom.NextUnit() * area.height));
                    if (session.Map.IsWalkable(goal)) RequestMove(s.Id, goal);
                }
                movement.Advance(s.Id, s.Movement, s.Stats.MovementSpeed, seconds);
                if (s.Work != null) session.Cultivation.Advance(s, seconds);
            }
            if (wanderSeconds <= 0) wanderSeconds = 2;
        }
    }
}
