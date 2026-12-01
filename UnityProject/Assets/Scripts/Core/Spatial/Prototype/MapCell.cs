using System;
using UnityEngine;

namespace DoomInc.Prototype
{
    [Serializable]
    public struct MapCell : IEquatable<MapCell>
    {
        public int X, Y;
        public MapCell(int x, int y) { X = x; Y = y; }
        public Vector2 Center => new Vector2(X + .5f, Y + .5f);
        public static MapCell FromWorld(Vector2 point) => new MapCell(Mathf.FloorToInt(point.x), Mathf.FloorToInt(point.y));
        public bool Equals(MapCell other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is MapCell cell && Equals(cell);
        public override int GetHashCode() => unchecked(X * 397 ^ Y);
        public override string ToString() => $"({X}, {Y})";
        public static bool operator ==(MapCell a, MapCell b) => a.Equals(b);
        public static bool operator !=(MapCell a, MapCell b) => !a.Equals(b);
    }

    public enum SpatialKind { Creature, Facility, NaturalObject, Character }

    public sealed class SpatialEntry
    {
        public long Id { get; }
        public SpatialKind Kind { get; }
        public RectInt Bounds { get; internal set; }
        public bool BlocksMovement { get; }
        public Vector2 Center => new Vector2(Bounds.x + Bounds.width * .5f, Bounds.y + Bounds.height * .5f);
        public MapCell Cell => new MapCell(Bounds.x, Bounds.y);
        public SpatialEntry(long id, SpatialKind kind, RectInt bounds, bool blocks)
        { Id = id; Kind = kind; Bounds = bounds; BlocksMovement = blocks; }
    }
}
