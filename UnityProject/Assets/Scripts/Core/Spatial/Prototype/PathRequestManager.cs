using System;
using System.Collections.Generic;

namespace DoomInc.Prototype
{
    public sealed class PathRequest
    {
        public long EntityId { get; internal set; }
        public long Sequence { get; internal set; }
        public long SessionGeneration { get; internal set; }
        public long Version { get; internal set; }
        public MapCell Start { get; internal set; }
        public MapCell Goal { get; internal set; }
        public bool Urgent { get; internal set; }
        public bool Ready { get; internal set; }
        public bool Completed { get; internal set; }
        public bool Cancelled { get; internal set; }
        public SearchStatus Status { get; internal set; }
        public GridPath Path { get; internal set; }
    }
    public sealed class PathRequestManager
    {
        private sealed class Slot { public GridAStarPathfinder Workspace; public PathSearchState Search; public PathRequest Request; }
        private readonly MapSpatialState map;
        private readonly Slot[] slots;
        private readonly LinkedList<PathRequest> waiting = new LinkedList<PathRequest>();
        private readonly Dictionary<long, PathRequest> latest = new Dictionary<long, PathRequest>();
        private double elapsed;
        private int urgentStreak, roundRobin;
        private bool stopped;
        internal void Stop() { Clear(); stopped = true; }
        public double AdmissionInterval { get; set; } = .2;
        public int FrameBudget { get; set; } = 256;
        public int Quantum { get; set; } = 32;
        public long SessionGeneration { get; }
        public int LastWork { get; private set; }
        public long TotalRequests { get; private set; }
        public long TotalWork { get; private set; }
        public int PendingCount => latest.Count;
        public PathRequestManager(MapSpatialState map, long sessionGeneration, int parallelSearches = 2)
        {
            if (parallelSearches < 1) throw new ArgumentOutOfRangeException(nameof(parallelSearches));
            this.map = map; SessionGeneration = sessionGeneration; slots = new Slot[parallelSearches];
            for (int i = 0; i < slots.Length; i++) slots[i] = new Slot { Workspace = new GridAStarPathfinder(map.Width * map.Height) };
        }
        public PathRequest Submit(long entity, long sequence, MapCell start, MapCell goal, bool urgent)
        {
            if (stopped) throw new ObjectDisposedException(nameof(PathRequestManager));
            Cancel(entity);
            var r = new PathRequest { EntityId = entity, Sequence = sequence, SessionGeneration = SessionGeneration, Start = start, Goal = goal, Version = map.TraversalVersion, Urgent = urgent, Ready = urgent, Status = SearchStatus.Searching };
            latest.Add(entity, r); waiting.AddLast(r); TotalRequests++; return r;
        }
        public void Cancel(long entity)
        {
            if (!latest.TryGetValue(entity, out var r)) return;
            r.Cancelled = true; latest.Remove(entity); waiting.Remove(r);
            foreach (var s in slots) if (ReferenceEquals(s.Request, r)) { s.Request = null; s.Search = null; }
        }
        public PathRequest Find(long entity) => latest.TryGetValue(entity, out var r) ? r : null;
        public PathRequest TakeCompleted(long entity)
        { var r = Find(entity); if (r == null || !r.Completed) return null; latest.Remove(entity); return r; }
        public void Clear() { waiting.Clear(); latest.Clear(); foreach (var s in slots) { s.Request = null; s.Search = null; } elapsed = 0; }
        public void Tick(double seconds)
        {
            if (stopped) throw new ObjectDisposedException(nameof(PathRequestManager));
            if (seconds < 0 || double.IsNaN(seconds) || double.IsInfinity(seconds) || AdmissionInterval <= 0 || double.IsNaN(AdmissionInterval) || double.IsInfinity(AdmissionInterval) || FrameBudget < 1 || Quantum < 1) throw new ArgumentOutOfRangeException();
            elapsed += seconds; LastWork = 0;
            if (elapsed + 1e-9 >= AdmissionInterval) { elapsed %= AdmissionInterval; foreach (var r in waiting) r.Ready = true; }
            // At most two admissions per tick; stale/invalid starts cannot spin through an unbounded queue.
            foreach (var s in slots)
            {
                if (s.Request != null) continue;
                var node = Pick(); if (node == null) continue;
                var r = node.Value; waiting.Remove(node); s.Request = r;
                if (r.Version != map.TraversalVersion) { Complete(s, SearchStatus.Stale, null); continue; }
                s.Search = s.Workspace.Begin(map, r.Start, r.Goal);
            }
            int idle = 0;
            while (LastWork < FrameBudget && idle < slots.Length)
            {
                var s = slots[roundRobin]; roundRobin = (roundRobin + 1) % slots.Length;
                if (s.Request == null) { idle++; continue; }
                idle = 0;
                int used = s.Search.Advance(Math.Min(Quantum, FrameBudget - LastWork)); LastWork += used;
                var status = s.Search.Status;
                if (status != SearchStatus.Searching && status != SearchStatus.Reconstructing) Complete(s, status, s.Search.Result);
            }
            TotalWork += LastWork;
        }
        private LinkedListNode<PathRequest> Pick()
        {
            LinkedListNode<PathRequest> normal = null, urgent = null;
            for (var n = waiting.First; n != null; n = n.Next)
            { if (!n.Value.Ready) continue; if (n.Value.Urgent) { if (urgent == null) urgent = n; } else if (normal == null) normal = n; }
            if (normal != null && (urgent == null || urgentStreak >= 4)) { urgentStreak = 0; return normal; }
            if (urgent != null) urgentStreak++;
            return urgent;
        }
        private static void Complete(Slot slot, SearchStatus status, GridPath path)
        { slot.Request.Status = status; slot.Request.Path = path; slot.Request.Completed = true; slot.Search = null; slot.Request = null; }
    }
}
