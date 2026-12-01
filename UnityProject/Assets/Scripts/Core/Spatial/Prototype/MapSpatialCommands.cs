using System;
using UnityEngine;

namespace DoomInc.Prototype
{
    public sealed class MapSpatialCommands
    {
        private readonly MapSpatialState map;
        private readonly Func<RectInt, bool> protectedArea;
        private bool closed;
        internal void Close() => closed = true;
        private void RequireOpen() { if (closed) throw new ObjectDisposedException(nameof(MapSpatialCommands)); }
        public MapSpatialCommands(MapSpatialState map, Func<RectInt, bool> protectedArea)
        { this.map = map; this.protectedArea = protectedArea; }
        public void Add(SpatialEntry entry)
        {
            RequireOpen(); if (entry == null) throw new ArgumentNullException(nameof(entry));
            if (entry.BlocksMovement && protectedArea != null && protectedArea(entry.Bounds)) throw new InvalidOperationException("Movement corridor is protected.");
            if ((entry.Kind == SpatialKind.Creature || entry.Kind == SpatialKind.Character) && (!map.IsInside(entry.Bounds) || !map.IsWalkable(entry.Cell))) throw new InvalidOperationException("Actor requires a walkable cell.");
            map.Add(entry);
        }
        public void Remove(long id) { RequireOpen(); map.Remove(id); }
        public void Move(long id, MapCell cell) { RequireOpen(); map.MoveCreature(id, cell); }
        public void SetTerrain(MapCell cell, bool blocked)
        {
            RequireOpen();
            if (blocked && protectedArea != null && protectedArea(new RectInt(cell.X, cell.Y, 1, 1))) throw new InvalidOperationException("Movement corridor is protected.");
            map.SetTerrain(cell, blocked);
        }
    }
}
