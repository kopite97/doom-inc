using System;
using System.Collections.Generic;
using UnityEngine;
namespace DoomInc.Prototype
{
    public sealed class FacilityManager
    {
        private readonly Dictionary<long, FacilityRuntimeState> states = new Dictionary<long, FacilityRuntimeState>();
        private readonly MapSpatialCommands commands;
        public IEnumerable<FacilityRuntimeState> States => states.Values;
        public int Count => states.Count;
        public FacilityManager(MapSpatialCommands commands) { this.commands = commands; }
        public FacilityRuntimeState Find(long id) => states.TryGetValue(id, out var s) ? s : null;
        public void Add(FacilityRuntimeState state, RectInt bounds)
        {
            if (state == null || state.Id <= 0 || states.ContainsKey(state.Id)) throw new ArgumentException("Duplicate facility.");
            commands.Add(new SpatialEntry(state.Id, SpatialKind.Facility, bounds, true)); states.Add(state.Id, state);
        }
        public void Remove(long id) { if (!states.ContainsKey(id)) return; commands.Remove(id); states.Remove(id); }
    }
}
