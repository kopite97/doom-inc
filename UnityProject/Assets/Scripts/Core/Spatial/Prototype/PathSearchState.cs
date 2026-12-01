using System;
using System.Collections.Generic;

namespace DoomInc.Prototype
{
    public sealed class PathSearchState
    {
        private struct Node { public int Index, G, F; }
        private readonly GridAStarPathfinder workspace;
        private readonly MapSpatialState map;
        private readonly MapCell goal;
        private readonly int generation, startIndex;
        private readonly List<Node> heap = new List<Node>();
        private readonly List<MapCell> reverse = new List<MapCell>();
        private int backtrack;
        public SearchStatus Status { get; private set; } = SearchStatus.Searching;
        public GridPath Result { get; private set; }
        public long Version { get; }
        public int WorkCount { get; private set; }
        internal PathSearchState(GridAStarPathfinder workspace, MapSpatialState map, MapCell start, MapCell goal, int generation)
        {
            this.workspace = workspace; this.map = map; this.goal = goal; this.generation = generation; Version = map.TraversalVersion;
            if (!map.IsWalkable(start) || !map.IsWalkable(goal)) { Status = SearchStatus.Unreachable; return; }
            startIndex = map.Offset(start); workspace.Seen[startIndex] = generation; workspace.Cost[startIndex] = 0; workspace.Parent[startIndex] = -1;
            Push(new Node { Index = startIndex, G = 0, F = GridAStarPathfinder.Estimate(start, goal) });
        }
        public int Advance(int budget)
        {
            if (budget < 0) throw new ArgumentOutOfRangeException(nameof(budget));
            if (map.TraversalVersion != Version) { Status = SearchStatus.Stale; return 0; }
            int used = 0;
            while (used < budget && (Status == SearchStatus.Searching || Status == SearchStatus.Reconstructing))
            {
                used++; WorkCount++;
                if (Status == SearchStatus.Reconstructing)
                {
                    reverse.Add(map.CellAt(backtrack));
                    if (backtrack == startIndex) { Result = new GridPath(reverse, workspace.Cost[map.Offset(goal)]); Status = SearchStatus.Found; }
                    else backtrack = workspace.Parent[backtrack];
                    continue;
                }
                if (heap.Count == 0) { Status = SearchStatus.Unreachable; break; }
                var node = Pop();
                if (node.G != workspace.Cost[node.Index]) continue;
                var cell = map.CellAt(node.Index);
                if (cell == goal) { backtrack = node.Index; Status = SearchStatus.Reconstructing; continue; }
                for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++)
                {
                    var next = new MapCell(cell.X + x, cell.Y + y);
                    if (!map.CanStep(cell, next)) continue;
                    int index = map.Offset(next), g = node.G + (x != 0 && y != 0 ? 14 : 10);
                    if (workspace.Seen[index] == generation && workspace.Cost[index] <= g) continue;
                    workspace.Seen[index] = generation; workspace.Cost[index] = g; workspace.Parent[index] = node.Index;
                    Push(new Node { Index = index, G = g, F = g + GridAStarPathfinder.Estimate(next, goal) });
                }
            }
            return used;
        }
        private static bool Less(Node a, Node b) => a.F < b.F || (a.F == b.F && (a.G < b.G || (a.G == b.G && a.Index < b.Index)));
        private void Push(Node n)
        {
            int i = heap.Count; heap.Add(n);
            while (i > 0) { int p = (i - 1) / 2; if (!Less(n, heap[p])) break; heap[i] = heap[p]; i = p; }
            heap[i] = n;
        }
        private Node Pop()
        {
            var result = heap[0]; var last = heap[heap.Count - 1]; heap.RemoveAt(heap.Count - 1);
            if (heap.Count == 0) return result;
            int i = 0;
            while (i * 2 + 1 < heap.Count)
            {
                int c = i * 2 + 1; if (c + 1 < heap.Count && Less(heap[c + 1], heap[c])) c++;
                if (!Less(heap[c], last)) break; heap[i] = heap[c]; i = c;
            }
            heap[i] = last; return result;
        }
    }
}
