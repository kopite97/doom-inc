using DoomInc.Prototype;
using NUnit.Framework;
namespace DoomInc.Tests.World
{
    public sealed class WorldUpdateTests
    {
        [Test] public void PauseLoadingAndDisposedSessionsDoNotAdvanceLogicOrPresentationTime()
        {
            using (var f = new WorldFixture())
            {
                long id = f.Creature(); f.Session.Creatures.RequestMove(id, new MapCell(9, 2)); var update = new WorldUpdateManager(f.Session); float presentation = -1;
                f.Session.Paused = true; update.Tick(20, null, dt => presentation = dt); Assert.That(f.Session.GameSeconds, Is.Zero); Assert.That(presentation, Is.Zero); Assert.That(f.Session.Paths.TotalWork, Is.Zero);
                f.Session.Paused = false; f.Session.Loading = true; update.Tick(20); Assert.That(f.Session.Paths.TotalWork, Is.Zero);
                f.Session.Loading = false; update.Tick(.1, () => Assert.That(f.Session.GameSeconds, Is.EqualTo(.1)), dt => presentation = dt); Assert.That(presentation, Is.EqualTo(.1f));
                f.Session.Dispose(); update.Tick(20, () => Assert.Fail("Disposed capture")); Assert.That(f.Session.Paths.PendingCount, Is.Zero);
            }
        }
        [Test] public void NewSessionClearsOldRequestsAndOwnsIndependentState()
        {
            using (var f = new WorldFixture())
            {
                long id = f.Creature(); var old = f.Session; old.Creatures.RequestMove(id, new MapCell(20, 20)); f.Sessions.New(f.Catalog);
                Assert.That(old.Disposed, Is.True); Assert.That(old.Paths.PendingCount, Is.Zero); Assert.That(f.Session.Creatures.Count, Is.Zero); Assert.That(f.Session.Generation, Is.GreaterThan(old.Generation)); Assert.That(f.Session.NextId, Is.EqualTo(1));
                Assert.That(old.Creatures.Count, Is.Zero); Assert.That(old.Creatures.ActiveCount, Is.Zero); Assert.That(old.Map.Count, Is.Zero);
                Assert.Throws<System.ObjectDisposedException>(() => old.Commands.SetTerrain(new MapCell(1, 1), true));
                Assert.Throws<System.ObjectDisposedException>(() => old.Paths.Submit(id, 2, new MapCell(2, 2), new MapCell(3, 3), true));
            }
        }
    }
}
