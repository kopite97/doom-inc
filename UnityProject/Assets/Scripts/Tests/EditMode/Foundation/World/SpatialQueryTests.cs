using System;
using System.Collections.Generic;
using System.Linq;
using DoomInc.Prototype;
using NUnit.Framework;
using UnityEngine;
namespace DoomInc.Tests.World
{
    public sealed class SpatialQueryTests
    {
        [Test] public void QueriesMatchBruteForceAcrossEdgesAndLargeFootprints()
        {
            var map = new MapSpatialState(250, 250); var commands = new MapSpatialCommands(map, null); var random = new System.Random(46);
            for (int i = 1; i <= 70; i++) commands.Add(new SpatialEntry(i, SpatialKind.Creature, new RectInt(random.Next(250), random.Next(250), 1, 1), false));
            commands.Add(new SpatialEntry(71, SpatialKind.Facility, new RectInt(120, 120, 23, 19), true));
            commands.Add(new SpatialEntry(72, SpatialKind.Facility, new RectInt(245, 245, 5, 5), true));
            var found = new List<long>();
            foreach (var point in new[] { new Vector2(0, 0), new Vector2(250, 250), new Vector2(143, 139), new Vector2(128, 128), new Vector2(-2, 130), new Vector2(77, 204) })
            {
                map.Index.QueryCircle(point, 16, found);
                CollectionAssert.AreEqual(map.Entries.Where(e => UniformSpatialGrid.DistanceSquared(e, point) <= 256).Select(e => e.Id).OrderBy(v => v).ToArray(), found);
                long nearest = map.Entries.OrderBy(e => UniformSpatialGrid.DistanceSquared(e, point)).ThenBy(e => e.Id).First().Id;
                Assert.That(map.Index.Nearest(point), Is.EqualTo(nearest), point.ToString());
            }
            map.Index.QueryRect(new Rect(120, 120, 24, 20), found, SpatialKind.Facility); CollectionAssert.AreEqual(new long[] { 71 }, found);
            map.Index.QueryCircle(new Vector2(250, 250), 0, found, SpatialKind.Facility); CollectionAssert.AreEqual(new long[] { 72 }, found);
        }
        [Test] public void MovementWithinAndAcrossBucketsUsesLatestPositionAndStableTies()
        {
            var map = new MapSpatialState(32, 32); var c = new MapSpatialCommands(map, null);
            c.Add(new SpatialEntry(2, SpatialKind.Creature, new RectInt(7, 7, 1, 1), false)); c.Add(new SpatialEntry(1, SpatialKind.Creature, new RectInt(9, 7, 1, 1), false));
            Assert.That(map.Index.Nearest(new Vector2(8.5f, 7.5f)), Is.EqualTo(1)); c.Move(2, new MapCell(6, 7)); Assert.That(map.Index.Nearest(new Vector2(7, 7)), Is.EqualTo(2));
            c.Move(2, new MapCell(18, 18)); var result = new List<long>(); map.Index.QueryCircle(new Vector2(7.5f, 7.5f), 1, result); Assert.That(result, Is.Empty);
            c.Remove(1); c.Remove(2); Assert.That(map.Index.Nearest(Vector2.zero), Is.Zero);
        }
    }
}
