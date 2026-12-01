using System;
using System.IO;
using System.Linq;
using DoomInc.Prototype;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;
namespace DoomInc.Tests.World
{
    public sealed class WorldPersistenceTests
    {
        private string root;
        [SetUp] public void SetUp() { root = Path.GetFullPath("Temp/PLAN-046-Saves/Tests/" + Guid.NewGuid().ToString("N")); }
        // Keep the isolated fixtures for evidence; never enumerate or clean the product save root.
        private sealed class FaultFiles : IPrototypeSaveFileAccess
        {
            private readonly PrototypeSaveFileAccess actual = new PrototypeSaveFileAccess();
            public string Fail;
            public Action DuringCommit;
            public bool Exists(string path) => actual.Exists(path);
            public string Read(string path) { if (Fail == "verify" && path.EndsWith("pending.json")) return "invalid"; return actual.Read(path); }
            public void CreateDirectory(string path) { if (Fail == "directory") throw new IOException("Injected directory failure"); actual.CreateDirectory(path); }
            public void WriteDurable(string path, string text) { if (Fail == "write") { actual.WriteDurable(path, "partial"); throw new IOException("Injected partial write"); } actual.WriteDurable(path, text); }
            public void Commit(string pending, string current, string backup) { if (Fail == "commit") throw new IOException("Injected commit failure"); DuringCommit?.Invoke(); actual.Commit(pending, current, backup); }
        }
        [Test] public void RealFileRoundTripPreservesSourceAndRebuildsCachesAcrossRuns()
        {
            using (var f = new WorldFixture())
            {
                long creature = f.Creature(); long facility = f.Session.AddFacility("cultivation-facility", new RectInt(7, 7, 2, 2));
                f.Session.Creatures.Find(creature).ApplyDamage(13); f.Session.Facilities.Find(facility).ApplyDamage(17); f.Session.Commands.SetTerrain(new MapCell(20, 20), true);
                f.Session.Creatures.RequestMove(creature, new MapCell(12, 2)); var update = new WorldUpdateManager(f.Session); update.Tick(.2); f.Session.Paused = true;
                var snapshot = PrototypeSessionSnapshot.Capture(f.Session); var store = new PrototypeSaveStore(root, f.Catalog); store.Save(snapshot); string first = f.Session.RunId;
                string text = File.ReadAllText(Path.Combine(store.RunDirectory(first), "current.json")); Assert.That(text, Does.Not.Contain("PathIndex").And.Not.Contain("Transform").And.Not.Contain("InstanceID"));
                var loaded = store.Load(first, false, out _); f.Sessions.Restore(f.Catalog, loaded);
                Assert.That(f.Session.Creatures.Find(creature).CurrentHealth, Is.EqualTo(87)); Assert.That(f.Session.Facilities.Find(facility).CurrentDurability, Is.EqualTo(183)); Assert.That(f.Session.Paused, Is.True); Assert.That(f.Session.GameSeconds, Is.EqualTo(.2)); Assert.That(f.Session.Map.IsWalkable(new MapCell(20, 20)), Is.False);
                Assert.That(f.Session.Creatures.Find(creature).Movement.Path, Is.Null); Assert.That(f.Session.Paths.PendingCount, Is.EqualTo(1)); Assert.That(f.Session.NextId, Is.EqualTo(snapshot.nextId)); Assert.That(f.Session.Map.Find(creature).Cell, Is.EqualTo(new MapCell(2, 2)));
                f.Sessions.New(f.Catalog); store.Save(PrototypeSessionSnapshot.Capture(f.Session)); Assert.That(f.Session.RunId, Is.Not.EqualTo(first)); Assert.That(File.ReadAllText(Path.Combine(store.RunDirectory(first), "current.json")), Is.EqualTo(text));
            }
        }
        [TestCase("directory")] [TestCase("write")] [TestCase("verify")] [TestCase("commit")]
        public void FailedWritesPreserveCurrentBackupAndLiveSession(string failure)
        {
            using (var f = new WorldFixture())
            {
                f.Creature(); var files = new FaultFiles(); var store = new PrototypeSaveStore(root, f.Catalog, files); var saves = new PrototypeSaveManager(f.Sessions, store);
                Assert.That(saves.Save(), Is.True); Assert.That(saves.Save(), Is.True); string dir = store.RunDirectory(f.Session.RunId); string current = File.ReadAllText(Path.Combine(dir, "current.json")), backup = File.ReadAllText(Path.Combine(dir, "previous.json")); var session = f.Session;
                files.Fail = failure; Assert.That(saves.SaveBeforeTransition(), Is.False); Assert.That(f.Session, Is.SameAs(session)); Assert.That(f.Session.CommitSequence, Is.EqualTo(2)); Assert.That(File.ReadAllText(Path.Combine(dir, "current.json")), Is.EqualTo(current)); Assert.That(File.ReadAllText(Path.Combine(dir, "previous.json")), Is.EqualTo(backup));
                files.Fail = null; Assert.That(saves.Save(), Is.True); Assert.That(f.Session.CommitSequence, Is.EqualTo(3));
            }
        }
        [Test] public void CorruptionRequiresExplicitBackupRecoveryAndRecoveryFailurePreservesFiles()
        {
            using (var f = new WorldFixture())
            {
                f.Creature(); var files = new FaultFiles(); var store = new PrototypeSaveStore(root, f.Catalog, files); var saves = new PrototypeSaveManager(f.Sessions, store); saves.Save(); saves.Save(); string dir = store.RunDirectory(f.Session.RunId);
                string previous = File.ReadAllText(Path.Combine(dir, "previous.json")); File.WriteAllText(Path.Combine(dir, "current.json"), "corrupt");
                Assert.Throws<Newtonsoft.Json.JsonReaderException>(() => store.Load(f.Session.RunId, false, out _)); store.Load(f.Session.RunId, true, out var timestamp);
                Assert.That(File.ReadAllText(Path.Combine(dir, "current.json")), Is.EqualTo("corrupt"), "Reading/declining an offer must not recover.");
                files.Fail = "commit"; Assert.Throws<IOException>(() => store.Recover(f.Session.RunId, timestamp)); Assert.That(File.ReadAllText(Path.Combine(dir, "current.json")), Is.EqualTo("corrupt")); Assert.That(File.ReadAllText(Path.Combine(dir, "previous.json")), Is.EqualTo(previous));
                files.Fail = null; Assert.Throws<InvalidOperationException>(() => store.Recover(f.Session.RunId, timestamp.AddSeconds(1))); var recovered = store.Recover(f.Session.RunId, timestamp); f.Sessions.Restore(f.Catalog, recovered); Assert.That(saves.Save(), Is.True); Assert.That(f.Session.CommitSequence, Is.EqualTo(2));
            }
        }
        [TestCase("result.json")] [TestCase("result.pending.json")]
        public void EndedRunRefusesCurrentBackupAndSave(string marker)
        {
            using (var f = new WorldFixture())
            {
                var store = new PrototypeSaveStore(root, f.Catalog); var saves = new PrototypeSaveManager(f.Sessions, store); saves.Save(); saves.Save(); File.WriteAllText(Path.Combine(store.RunDirectory(f.Session.RunId), marker), "incomplete marker");
                Assert.Throws<InvalidOperationException>(() => store.Load(f.Session.RunId, false, out _)); Assert.Throws<InvalidOperationException>(() => store.Load(f.Session.RunId, true, out _)); Assert.That(saves.Save(), Is.False);
            }
        }
        [Test] public void InvalidCandidatesNeverPublishAndMissingFieldsAreRejected()
        {
            using (var f = new WorldFixture())
            {
                f.Creature(); f.Creature(3, 3); var original = f.Session;
                Action<Action<PrototypeSessionSnapshot>> reject = mutation => { var snapshot = PrototypeSessionSnapshot.Capture(original); mutation(snapshot); Assert.Catch(() => f.Sessions.Restore(f.Catalog, snapshot)); Assert.That(f.Session, Is.SameAs(original)); Assert.That(original.Disposed, Is.False); };
                reject(s => s.entities[1].id = s.entities[0].id); reject(s => s.entities[0].definitionId = "missing"); reject(s => s.entities[0].x = -1); reject(s => s.nextId = 1); reject(s => s.gameSeconds = double.NaN); reject(s => s.entities[0].targetId = 999); reject(s => s.blockedCells.Add(2 + 2 * 32));
                string signature = PrototypeContentSignature.Compute(f.Catalog); var encoded = JObject.Parse(PrototypeSaveCodec.Encode(PrototypeSessionSnapshot.Capture(original), signature, DateTimeOffset.UtcNow));
                var wrongVersion = (JObject)encoded.DeepClone(); wrongVersion["schema"] = 999; Assert.Throws<NotSupportedException>(() => PrototypeSaveCodec.Decode(wrongVersion.ToString(), signature, original.RunId, out _));
                Assert.Throws<NotSupportedException>(() => PrototypeSaveCodec.Decode(encoded.ToString(), "different", original.RunId, out _));
                encoded.Remove("checksum"); Assert.Catch<Newtonsoft.Json.JsonException>(() => PrototypeSaveCodec.Decode(encoded.ToString(), signature, original.RunId, out _));
            }
        }
        [Test] public void AutoSaveExcludesPauseLoadingAndRetriesWithoutLosingElapsedTime()
        {
            using (var f = new WorldFixture())
            {
                var files = new FaultFiles(); var saves = new PrototypeSaveManager(f.Sessions, new PrototypeSaveStore(root, f.Catalog, files));
                saves.Tick(299); Assert.That(saves.SuccessCount, Is.Zero); f.Session.Paused = true; saves.Tick(900); f.Session.Paused = false; f.Session.Loading = true; saves.Tick(900); f.Session.Loading = false;
                Assert.That(saves.SinceSuccess, Is.EqualTo(299)); files.Fail = "write"; saves.Tick(1); Assert.That(saves.SinceSuccess, Is.EqualTo(300)); Assert.That(saves.SuccessCount, Is.Zero);
                files.Fail = null; saves.Tick(4); Assert.That(saves.SuccessCount, Is.Zero); saves.Tick(1); Assert.That(saves.SuccessCount, Is.EqualTo(1)); Assert.That(saves.SinceSuccess, Is.Zero);
                saves.Tick(200); Assert.That(saves.Save(), Is.True); Assert.That(saves.SinceSuccess, Is.Zero);
            }
        }
        [Test] public void OldCompletionCannotResetNewSessionsSaveState()
        {
            using (var f = new WorldFixture())
            {
                var files = new FaultFiles(); var saves = new PrototypeSaveManager(f.Sessions, new PrototypeSaveStore(root, f.Catalog, files)); var old = f.Session;
                files.DuringCommit = () => f.Sessions.New(f.Catalog); Assert.That(saves.Save(), Is.False); Assert.That(old.Disposed, Is.True); Assert.That(f.Session.CommitSequence, Is.Zero); Assert.That(saves.SuccessCount, Is.Zero);
                files.DuringCommit = null; saves.Tick(299); Assert.That(saves.SuccessCount, Is.Zero); saves.Tick(1); Assert.That(saves.SuccessCount, Is.EqualTo(1));
            }
        }
        [Test] public void IncompatibleCurrentCannotBeOverwrittenByBackupRecovery()
        {
            using (var f = new WorldFixture())
            {
                var store = new PrototypeSaveStore(root, f.Catalog); var saves = new PrototypeSaveManager(f.Sessions, store); saves.Save(); saves.Save();
                string path = Path.Combine(store.RunDirectory(f.Session.RunId), "current.json"); var json = JObject.Parse(File.ReadAllText(path)); json["schema"] = 999; string incompatible = json.ToString(); File.WriteAllText(path, incompatible);
                store.Load(f.Session.RunId, true, out var timestamp); Assert.Throws<NotSupportedException>(() => store.Recover(f.Session.RunId, timestamp)); Assert.That(File.ReadAllText(path), Is.EqualTo(incompatible)); Assert.That(saves.Save(), Is.False);
            }
        }
    }
}
