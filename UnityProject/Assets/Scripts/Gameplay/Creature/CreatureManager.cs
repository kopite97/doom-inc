using System;
using System.Collections.Generic;
using UnityEngine;
namespace DoomInc.Prototype
{
    public sealed class CreatureManager
    {
        private readonly Dictionary<long, CreatureRuntimeState> states = new Dictionary<long, CreatureRuntimeState>();
        private readonly HashSet<long> active = new HashSet<long>();
        private readonly List<long> iteration = new List<long>();
        private readonly MapSpatialCommands commands;
        private readonly MovementProcessor movement;
        public IEnumerable<CreatureRuntimeState> States => states.Values;
        public int Count => states.Count;
        public int ActiveCount => active.Count;
        public CreatureManager(MapSpatialState map, MapSpatialCommands commands, PathRequestManager paths)
        { this.commands = commands; movement = new MovementProcessor(map, commands, paths); }
        public CreatureRuntimeState Find(long id) => states.TryGetValue(id, out var state) ? state : null;
        public void Add(CreatureRuntimeState state, MapCell cell)
        {
            if (state == null || state.Id <= 0 || states.ContainsKey(state.Id)) throw new ArgumentException("Duplicate creature.");
            commands.Add(new SpatialEntry(state.Id, SpatialKind.Creature, new RectInt(cell.X, cell.Y, 1, 1), false)); states.Add(state.Id, state);
        }
        public void Remove(long id) { if (!states.ContainsKey(id)) return; Cancel(id); commands.Remove(id); states.Remove(id); }
        public void RequestMove(long id, MapCell goal, long targetId = 0)
        { var state = Find(id) ?? throw new ArgumentException("Creature missing."); movement.Request(id, state.Movement, goal, targetId); active.Add(id); }
        public void RestoreIntent(long id, MovementStatus status, bool hasGoal, MapCell goal, long target)
        { var state = Find(id) ?? throw new ArgumentException("Creature missing."); movement.Restore(id, state.Movement, status, hasGoal, goal, target); if (hasGoal) active.Add(id); }
        public void Cancel(long id) { var state = Find(id); if (state == null) return; movement.Cancel(id, state.Movement); active.Remove(id); }
        public Vector2 DisplayPosition(long id) => movement.Display(id, Find(id).Movement);
        public bool Protects(RectInt area)
        { foreach (var state in states.Values) if (movement.Protects(state.Id, state.Movement, area)) return true; return false; }
        public void Tick(double seconds)
        {
            iteration.Clear(); iteration.AddRange(active);
            foreach (long id in iteration)
            {
                var state = Find(id); if (state == null || !active.Contains(id)) continue;
                movement.Advance(id, state.Movement, state.Stats.MovementSpeed, seconds);
                if (!state.Movement.HasGoal) active.Remove(id);
            }
        }
    }
}
