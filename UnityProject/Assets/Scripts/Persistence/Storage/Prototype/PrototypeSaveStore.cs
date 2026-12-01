using System;
using System.IO;
namespace DoomInc.Prototype
{
    public sealed class PrototypeSaveStore
    {
        private readonly string root;
        private readonly IPrototypeSaveFileAccess files;
        private readonly PrototypeDefinitionCatalog catalog;
        private readonly string signature;
        private bool writing;
        public PrototypeSaveStore(string root, PrototypeDefinitionCatalog catalog, IPrototypeSaveFileAccess files = null)
        { this.root = Path.GetFullPath(root); this.catalog = catalog; signature = PrototypeContentSignature.Compute(catalog); this.files = files ?? new PrototypeSaveFileAccess(); }
        public string RunDirectory(string id)
        { if (!Guid.TryParseExact(id, "N", out _)) throw new ArgumentException("Invalid run ID."); return Path.Combine(root, id); }
        private void CheckActive(string id)
        { string d = RunDirectory(id); if (files.Exists(Path.Combine(d, "result.json")) || files.Exists(Path.Combine(d, "result.pending.json"))) throw new InvalidOperationException("Ended session cannot resume or save."); }
        private PrototypeSessionSnapshot ReadValidated(string path, string id, out DateTimeOffset timestamp)
        {
            var snapshot = PrototypeSaveCodec.Decode(files.Read(path), signature, id, out timestamp);
            using (PrototypeSessionRestorer.Restore(catalog, snapshot, 0)) { }
            return snapshot;
        }
        public PrototypeSessionSnapshot Load(string id, bool backup, out DateTimeOffset timestamp)
        { CheckActive(id); return ReadValidated(Path.Combine(RunDirectory(id), backup ? "previous.json" : "current.json"), id, out timestamp); }
        public void Save(PrototypeSessionSnapshot snapshot)
        {
            if (writing) throw new InvalidOperationException("Save already in progress.");
            writing = true;
            try
            {
                CheckActive(snapshot.runId); using (PrototypeSessionRestorer.Restore(catalog, snapshot, 0)) { }
                string d = RunDirectory(snapshot.runId), current = Path.Combine(d, "current.json"), pending = Path.Combine(d, "pending.json"), previous = Path.Combine(d, "previous.json");
                bool currentValid = false;
                if (files.Exists(current))
                {
                    PrototypeSessionSnapshot old = null;
                    try { old = ReadValidated(current, snapshot.runId, out _); currentValid = true; }
                    catch (NotSupportedException) { throw; }
                    catch (FormatException) { }
                    catch (Newtonsoft.Json.JsonException) { }
                    // Corrupt state cannot be silently overwritten; recovery explicitly creates a new valid current.
                    if (!currentValid) throw new FormatException("Current save requires confirmed recovery.");
                    if (snapshot.commitSequence <= old.commitSequence) throw new InvalidOperationException("Stale save sequence.");
                }
                files.CreateDirectory(d); files.WriteDurable(pending, PrototypeSaveCodec.Encode(snapshot, signature, DateTimeOffset.UtcNow));
                ReadValidated(pending, snapshot.runId, out _); CheckActive(snapshot.runId);
                files.Commit(pending, current, currentValid ? previous : null);
            }
            finally { writing = false; }
        }
        public PrototypeSessionSnapshot Recover(string id, DateTimeOffset expectedTimestamp)
        {
            if (writing) throw new InvalidOperationException("Save already in progress.");
            writing = true;
            try
            {
                CheckActive(id);
                string current = Path.Combine(RunDirectory(id), "current.json");
                if (files.Exists(current))
                {
                    try { PrototypeSaveCodec.Decode(files.Read(current), signature, id, out _); }
                    catch (FormatException) { }
                    catch (Newtonsoft.Json.JsonException) { }
                    // NotSupportedException deliberately propagates: recovery must preserve incompatible originals.
                }
                var snapshot = Load(id, true, out var actual);
                if (actual != expectedTimestamp) throw new InvalidOperationException("Backup changed; confirm again.");
                string d = RunDirectory(id), pending = Path.Combine(d, "pending.json");
                files.WriteDurable(pending, PrototypeSaveCodec.Encode(snapshot, signature, actual));
                ReadValidated(pending, id, out _); CheckActive(id);
                files.Commit(pending, Path.Combine(d, "current.json"), null); return snapshot;
            }
            finally { writing = false; }
        }
    }
}
