using System;
using System.Collections.Generic;
using UnityEngine;

namespace DoomInc.Prototype
{
    public sealed class MapSpatialState
    {
        private readonly Dictionary<long, SpatialEntry> entries = new Dictionary<long, SpatialEntry>();
        private readonly long[] occupancy;
        private readonly bool[] terrainBlocked;
        public int Width { get; }
        public int Height { get; }
        public long TraversalVersion { get; private set; }
        public long EntityVersion { get; private set; }
        public long TerrainVersion { get; private set; }
        public UniformSpatialGrid Index { get; }
        public IEnumerable<SpatialEntry> Entries => entries.Values;
        public int Count => entries.Count;
        public MapSpatialState(int width, int height, int bucketSize = 8)
        {
            if (width < 1 || height < 1 || (long)width * height > 1000000) throw new ArgumentOutOfRangeException();
            Width = width; Height = height;
            occupancy = new long[width * height]; terrainBlocked = new bool[width * height];
            Index = new UniformSpatialGrid(width, height, bucketSize);
        }
        public bool Contains(MapCell p) => p.X >= 0 && p.Y >= 0 && p.X < Width && p.Y < Height;
        public int Offset(MapCell p) { if (!Contains(p)) throw new ArgumentOutOfRangeException(nameof(p)); return p.Y * Width + p.X; }
        public MapCell CellAt(int index) => new MapCell(index % Width, index / Width);
        public bool IsWalkable(MapCell p) => Contains(p) && !terrainBlocked[p.Y * Width + p.X] && occupancy[p.Y * Width + p.X] == 0;
        public bool IsTerrainBlocked(MapCell p) => terrainBlocked[Offset(p)];
        public SpatialEntry Find(long id) => entries.TryGetValue(id, out var entry) ? entry : null;
        public bool CanStep(MapCell from, MapCell to)
        {
            int dx = to.X - from.X, dy = to.Y - from.Y;
            if (!Contains(from) || Math.Abs(dx) > 1 || Math.Abs(dy) > 1 || (dx == 0 && dy == 0) || !IsWalkable(to)) return false;
            return dx == 0 || dy == 0 || (IsWalkable(new MapCell(from.X + dx, from.Y)) && IsWalkable(new MapCell(from.X, from.Y + dy)));
        }
        public bool IsInside(RectInt rect) => rect.width > 0 && rect.height > 0 && rect.x >= 0 && rect.y >= 0 && (long)rect.x + rect.width <= Width && (long)rect.y + rect.height <= Height;
        internal void Add(SpatialEntry entry)
        {
            if (entry == null || entry.Id <= 0 || entries.ContainsKey(entry.Id) || !IsInside(entry.Bounds)) throw new ArgumentException("Invalid spatial entry.");
            if (entry.BlocksMovement)
                foreach (var p in entry.Bounds.allPositionsWithin)
                    if (occupancy[p.y * Width + p.x] != 0 || terrainBlocked[p.y * Width + p.x]) throw new InvalidOperationException("Occupied cell.");
            entries.Add(entry.Id, entry); Index.Add(entry); EntityVersion++;
            if (entry.BlocksMovement) { Fill(entry.Bounds, entry.Id); TraversalVersion++; }
        }
        internal void Remove(long id)
        {
            var entry = Find(id); if (entry == null) return;
            Index.Remove(entry); entries.Remove(id); EntityVersion++;
            if (entry.BlocksMovement) { Fill(entry.Bounds, 0); TraversalVersion++; }
        }
        internal void MoveCreature(long id, MapCell cell)
        {
            var entry = Find(id);
            if (entry == null || (entry.Kind != SpatialKind.Creature && entry.Kind != SpatialKind.Character) || !IsWalkable(cell)) throw new InvalidOperationException("Invalid move.");
            var old = entry.Bounds; entry.Bounds = new RectInt(cell.X, cell.Y, 1, 1); Index.Move(entry, old);
        }
        internal void SetTerrain(MapCell cell, bool blocked)
        {
            int index = Offset(cell); if (terrainBlocked[index] == blocked) return;
            if (blocked && occupancy[index] != 0) throw new InvalidOperationException("Occupied terrain.");
            terrainBlocked[index] = blocked; TraversalVersion++; TerrainVersion++;
        }
        private void Fill(RectInt bounds, long id) { foreach (var p in bounds.allPositionsWithin) occupancy[p.y * Width + p.x] = id; }
    }
}
