using System;
using System.Collections.Generic;
using UnityEngine;

namespace DoomInc.Prototype
{
    public sealed class UniformSpatialGrid
    {
        private readonly List<SpatialEntry>[] buckets;
        private readonly HashSet<long> visited = new HashSet<long>();
        private readonly int columns, rows;
        public int BucketSize { get; }
        public int LastCandidateCount { get; private set; }
        public UniformSpatialGrid(int width, int height, int size)
        {
            if (size < 1) throw new ArgumentOutOfRangeException(nameof(size));
            BucketSize = size; columns = (width + size - 1) / size; rows = (height + size - 1) / size;
            buckets = new List<SpatialEntry>[columns * rows];
        }
        private RectInt BucketRect(RectInt r) => new RectInt(r.x / BucketSize, r.y / BucketSize, (r.xMax - 1) / BucketSize - r.x / BucketSize + 1, (r.yMax - 1) / BucketSize - r.y / BucketSize + 1);
        internal void Add(SpatialEntry entry)
        {
            foreach (var p in BucketRect(entry.Bounds).allPositionsWithin)
            { int i = p.y * columns + p.x; if (buckets[i] == null) buckets[i] = new List<SpatialEntry>(); buckets[i].Add(entry); }
        }
        internal void Remove(SpatialEntry entry) => Remove(entry, entry.Bounds);
        private void Remove(SpatialEntry entry, RectInt bounds)
        { foreach (var p in BucketRect(bounds).allPositionsWithin) buckets[p.y * columns + p.x]?.Remove(entry); }
        internal void Move(SpatialEntry entry, RectInt old)
        { if (BucketRect(old) == BucketRect(entry.Bounds)) return; Remove(entry, old); Add(entry); }
        public static float DistanceSquared(SpatialEntry e, Vector2 p)
        {
            if (e.Kind != SpatialKind.Facility) return (e.Center - p).sqrMagnitude;
            float dx = Mathf.Max(Mathf.Max(e.Bounds.x - p.x, 0), p.x - e.Bounds.xMax);
            float dy = Mathf.Max(Mathf.Max(e.Bounds.y - p.y, 0), p.y - e.Bounds.yMax);
            return dx * dx + dy * dy;
        }
        public void QueryCircle(Vector2 center, float radius, List<long> output, SpatialKind? kind = null)
        {
            if (radius < 0 || float.IsNaN(radius) || float.IsInfinity(radius)) throw new ArgumentOutOfRangeException(nameof(radius));
            Query(new Rect(center.x - radius, center.y - radius, radius * 2, radius * 2), center, radius * radius, output, kind, true);
        }
        public void QueryRect(Rect rect, List<long> output, SpatialKind? kind = null) => Query(rect, default, 0, output, kind, false);
        private void Query(Rect rect, Vector2 center, float radiusSquared, List<long> output, SpatialKind? kind, bool circle)
        {
            output.Clear(); visited.Clear(); LastCandidateCount = 0;
            int xmin = Mathf.Max(0, Mathf.FloorToInt(rect.xMin / BucketSize)), xmax = Mathf.Min(columns - 1, Mathf.FloorToInt(rect.xMax / BucketSize));
            int ymin = Mathf.Max(0, Mathf.FloorToInt(rect.yMin / BucketSize)), ymax = Mathf.Min(rows - 1, Mathf.FloorToInt(rect.yMax / BucketSize));
            // Include the preceding bucket for closed boundary intersections with facility bounds.
            xmin = Mathf.Max(0, xmin - 1); ymin = Mathf.Max(0, ymin - 1);
            for (int y = ymin; y <= ymax; y++) for (int x = xmin; x <= xmax; x++)
            {
                var list = buckets[y * columns + x]; if (list == null) continue;
                foreach (var e in list)
                {
                    if (!visited.Add(e.Id)) continue; LastCandidateCount++;
                    if (kind.HasValue && e.Kind != kind.Value) continue;
                    bool match = circle ? DistanceSquared(e, center) <= radiusSquared : e.Kind == SpatialKind.Facility
                        ? e.Bounds.x <= rect.xMax && e.Bounds.xMax >= rect.xMin && e.Bounds.y <= rect.yMax && e.Bounds.yMax >= rect.yMin
                        : e.Center.x >= rect.xMin && e.Center.x <= rect.xMax && e.Center.y >= rect.yMin && e.Center.y <= rect.yMax;
                    if (match) output.Add(e.Id);
                }
            }
            output.Sort();
        }
        public long Nearest(Vector2 point, SpatialKind? kind = null)
        {
            visited.Clear(); LastCandidateCount = 0;
            int cx = Mathf.Clamp(Mathf.FloorToInt(point.x / BucketSize), 0, columns - 1), cy = Mathf.Clamp(Mathf.FloorToInt(point.y / BucketSize), 0, rows - 1);
            float best = float.PositiveInfinity; long id = 0;
            for (int ring = 0; ring < Math.Max(columns, rows); ring++)
            {
                int left = Math.Max(0, cx - ring), right = Math.Min(columns - 1, cx + ring), bottom = Math.Max(0, cy - ring), top = Math.Min(rows - 1, cy + ring);
                for (int y = bottom; y <= top; y++) for (int x = left; x <= right; x++)
                {
                    if (Math.Max(Math.Abs(x - cx), Math.Abs(y - cy)) != ring) continue;
                    var list = buckets[y * columns + x]; if (list == null) continue;
                    foreach (var e in list)
                    {
                        if (!visited.Add(e.Id)) continue; LastCandidateCount++;
                        if (kind.HasValue && e.Kind != kind.Value) continue;
                        float d = DistanceSquared(e, point);
                        if (d < best || (d == best && (id == 0 || e.Id < id))) { best = d; id = e.Id; }
                    }
                }
                float unseen = float.PositiveInfinity;
                if (left > 0) unseen = Math.Min(unseen, Math.Max(0, point.x - left * BucketSize));
                if (right < columns - 1) unseen = Math.Min(unseen, Math.Max(0, (right + 1) * BucketSize - point.x));
                if (bottom > 0) unseen = Math.Min(unseen, Math.Max(0, point.y - bottom * BucketSize));
                if (top < rows - 1) unseen = Math.Min(unseen, Math.Max(0, (top + 1) * BucketSize - point.y));
                if (float.IsPositiveInfinity(unseen) || best < unseen * unseen) break;
            }
            return id;
        }
    }
}
