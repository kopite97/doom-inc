using System;
using System.Collections.Generic;

namespace DoomInc.Prototype
{
    public sealed class GridAStarPathfinder
    {
        internal readonly int[] Seen, Cost, Parent;
        internal int Generation;
        public GridAStarPathfinder(int cells) { Seen = new int[cells]; Cost = new int[cells]; Parent = new int[cells]; }
        public PathSearchState Begin(MapSpatialState map, MapCell start, MapCell goal)
        {
            if (Seen.Length != map.Width * map.Height) throw new ArgumentException("Workspace size mismatch.");
            if (Generation == int.MaxValue) { Array.Clear(Seen, 0, Seen.Length); Generation = 0; }
            return new PathSearchState(this, map, start, goal, ++Generation);
        }
        public static int Estimate(MapCell a, MapCell b)
        { int dx = Math.Abs(a.X - b.X), dy = Math.Abs(a.Y - b.Y); return 10 * Math.Max(dx, dy) + 4 * Math.Min(dx, dy); }
    }
    public enum SearchStatus { Searching, Reconstructing, Found, Unreachable, Stale }
    public sealed class GridPath
    {
        private readonly List<MapCell> reverse;
        public int Count => reverse.Count;
        public int Cost { get; }
        public MapCell this[int i] => reverse[reverse.Count - 1 - i];
        internal GridPath(List<MapCell> reverse, int cost) { this.reverse = reverse; Cost = cost; }
    }
}
