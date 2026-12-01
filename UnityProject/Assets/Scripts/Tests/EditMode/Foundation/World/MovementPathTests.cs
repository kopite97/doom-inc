using System;
using DoomInc.Prototype;
using NUnit.Framework;
using UnityEngine;
namespace DoomInc.Tests.World
{
    public sealed class MovementPathTests
    {
        private static GridPath Search(MapSpatialState map, MapCell from, MapCell to)
        {
            var work = new GridAStarPathfinder(map.Width * map.Height).Begin(map, from, to);
            for (int frame = 0; frame < 10000 && (work.Status == SearchStatus.Searching || work.Status == SearchStatus.Reconstructing); frame++) Assert.That(work.Advance(7), Is.LessThanOrEqualTo(7));
            return work.Result;
        }
        [Test] public void AStarMatchesIndependentDijkstraAndDoesNotCutCorners()
        {
            var random = new System.Random(46);
            for (int sample = 0; sample < 8; sample++)
            {
                var map = new MapSpatialState(16, 16); var commands = new MapSpatialCommands(map, null);
                for (int i = 1; i < 255; i++) if (random.NextDouble() < .24) commands.SetTerrain(map.CellAt(i), true);
                var path = Search(map, new MapCell(0, 0), new MapCell(15, 15)); int expected = Dijkstra(map);
                Assert.That(path == null ? int.MaxValue : path.Cost, Is.EqualTo(expected));
                if (path != null) for (int i = 1; i < path.Count; i++) Assert.That(map.CanStep(path[i - 1], path[i]), Is.True);
            }
            var corner = new MapSpatialState(2, 2); var c = new MapSpatialCommands(corner, null); c.SetTerrain(new MapCell(1, 0), true); c.SetTerrain(new MapCell(0, 1), true); Assert.That(Search(corner, new MapCell(0, 0), new MapCell(1, 1)), Is.Null);
        }
        private static int Dijkstra(MapSpatialState map)
        {
            int count = map.Width * map.Height; var cost = new int[count]; var closed = new bool[count]; for (int i = 0; i < count; i++) cost[i] = int.MaxValue; cost[0] = 0;
            for (int step = 0; step < count; step++)
            {
                int best = -1; for (int i = 0; i < count; i++) if (!closed[i] && cost[i] != int.MaxValue && (best < 0 || cost[i] < cost[best])) best = i;
                if (best < 0 || best == count - 1) break; closed[best] = true; var from = map.CellAt(best);
                for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) { var to = new MapCell(from.X + dx, from.Y + dy); if (!map.CanStep(from, to)) continue; int index = map.Offset(to); cost[index] = Math.Min(cost[index], cost[best] + (dx != 0 && dy != 0 ? 14 : 10)); }
            }
            return cost[count - 1];
        }
        [TestCase(.1)] [TestCase(.25)] [TestCase(1.0)]
        public void MovementIsTimeBasedAndReusesPath(double step)
        {
            using (var f = new WorldFixture())
            {
                long id = f.Creature(); f.Session.Creatures.RequestMove(id, new MapCell(12, 2));
                while (!f.Session.Paths.Find(id).Completed) f.Session.Paths.Tick(.2);
                f.Session.Creatures.Tick(0); long requests = f.Session.Paths.TotalRequests;
                for (double time = 0; time < 5 - 1e-8; time += step) f.Session.Creatures.Tick(step);
                Assert.That(f.Session.Map.Find(id).Cell, Is.EqualTo(new MapCell(12, 2))); Assert.That(f.Session.Creatures.Find(id).Movement.Status, Is.EqualTo(MovementStatus.Arrived)); Assert.That(f.Session.Paths.TotalRequests, Is.EqualTo(requests));
            }
        }
        [Test] public void InflightDiagonalIsProtectedAndFutureObstacleInvalidatesSafely()
        {
            using (var f = new WorldFixture())
            {
                long id = f.Creature(); f.Session.Creatures.RequestMove(id, new MapCell(6, 6)); f.Session.Paths.Tick(.2); f.Session.Creatures.Tick(.1);
                long version = f.Session.Map.TraversalVersion;
                foreach (var cell in new[] { new MapCell(2, 2), new MapCell(3, 3), new MapCell(2, 3), new MapCell(3, 2) }) Assert.Throws<InvalidOperationException>(() => f.Session.Commands.SetTerrain(cell, true));
                Assert.That(f.Session.Map.TraversalVersion, Is.EqualTo(version)); f.Session.Commands.SetTerrain(new MapCell(4, 4), true); f.Session.Creatures.Tick(2);
                Assert.That(f.Session.Map.Find(id).Cell, Is.EqualTo(new MapCell(3, 3))); Assert.That(f.Session.Creatures.Find(id).Movement.Status, Is.EqualTo(MovementStatus.WaitingForPath));
                var update = new WorldUpdateManager(f.Session); for (int i = 0; i < 60; i++) update.Tick(.1);
                Assert.That(f.Session.Map.Find(id).Cell, Is.EqualTo(new MapCell(6, 6)));
            }
        }
        [Test] public void UnreachableDoesNotRetryUntilMapChangesAndRemovedTargetCancels()
        {
            using (var f = new WorldFixture())
            {
                long id = f.Creature(); f.Session.Commands.SetTerrain(new MapCell(6, 6), true); f.Session.Creatures.RequestMove(id, new MapCell(6, 6)); var update = new WorldUpdateManager(f.Session); update.Tick(.2); long requests = f.Session.Paths.TotalRequests;
                for (int i = 0; i < 20; i++) update.Tick(.2); Assert.That(f.Session.Paths.TotalRequests, Is.EqualTo(requests)); Assert.That(f.Session.Creatures.Find(id).Movement.Status, Is.EqualTo(MovementStatus.Unreachable));
                f.Session.Commands.SetTerrain(new MapCell(6, 6), false); update.Tick(.2); Assert.That(f.Session.Paths.TotalRequests, Is.GreaterThan(requests));
                long target = f.Creature(9, 9); f.Session.Creatures.RequestMove(id, new MapCell(9, 9), target); f.Session.Remove(target); Assert.That(f.Session.Creatures.Find(id).Movement.Status, Is.EqualTo(MovementStatus.Cancelled)); Assert.That(f.Session.Paths.Find(id), Is.Null);
            }
        }
    }
}
