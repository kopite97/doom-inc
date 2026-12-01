using DoomInc.Prototype;
using NUnit.Framework;
namespace DoomInc.Tests.World
{
    public sealed class PathRequestTests
    {
        [Test] public void AdmissionIntervalAndTotalBudgetIncludeReconstruction()
        {
            var map = new MapSpatialState(250, 250); var manager = new PathRequestManager(map, 42) { FrameBudget = 13, Quantum = 5 };
            var normal = manager.Submit(1, 1, new MapCell(0, 0), new MapCell(249, 249), false); manager.Tick(.199); Assert.That(manager.LastWork, Is.Zero);
            manager.Tick(.001); Assert.That(manager.LastWork, Is.EqualTo(13)); var urgent = manager.Submit(2, 1, new MapCell(249, 0), new MapCell(0, 249), true);
            bool reconstructionSeen = false;
            for (int i = 0; i < 200 && (!normal.Completed || !urgent.Completed); i++) { manager.Tick(.001); Assert.That(manager.LastWork, Is.LessThanOrEqualTo(13)); if (manager.TotalWork > 500 && !normal.Completed) reconstructionSeen = true; }
            Assert.That(normal.Completed && urgent.Completed && reconstructionSeen, Is.True); Assert.That(normal.Path.Count, Is.EqualTo(250)); Assert.That(normal.SessionGeneration, Is.EqualTo(42));
        }
        [Test] public void LatestRequestWinsAndUrgentFloodDoesNotStarveNormal()
        {
            var map = new MapSpatialState(16, 16); var manager = new PathRequestManager(map, 1, 1);
            var old = manager.Submit(1, 1, new MapCell(0, 0), new MapCell(15, 15), true); var latest = manager.Submit(1, 2, new MapCell(0, 0), new MapCell(1, 0), true); Assert.That(old.Cancelled, Is.True);
            var normal = manager.Submit(100, 1, new MapCell(0, 0), new MapCell(1, 0), false);
            for (int i = 2; i < 12; i++) manager.Submit(i, 1, new MapCell(0, 0), new MapCell(1, 0), true);
            for (int i = 0; i < 5; i++) manager.Tick(.2);
            Assert.That(latest.Completed, Is.True); Assert.That(normal.Completed, Is.True); Assert.That(manager.TakeCompleted(1).Sequence, Is.EqualTo(2));
        }
        [Test] public void TraversalChangeMarksSearchStale()
        {
            var map = new MapSpatialState(32, 32); var manager = new PathRequestManager(map, 1) { FrameBudget = 1 }; var request = manager.Submit(1, 1, new MapCell(0, 0), new MapCell(31, 31), true); manager.Tick(.1);
            new MapSpatialCommands(map, null).SetTerrain(new MapCell(5, 5), true); manager.Tick(.1); Assert.That(request.Status, Is.EqualTo(SearchStatus.Stale)); Assert.That(request.Completed, Is.True);
        }
    }
}
