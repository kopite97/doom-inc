using System;
using System.Text;
using Newtonsoft.Json;
namespace DoomInc.Prototype
{
    [JsonObject(ItemRequired = Required.Always)]
    public sealed class PrototypeSaveEnvelope
    {
        public int schema;
        public string contentSignature, runId, savedUtc, checksum, body;
        public long commitSequence;
        public int bodyLength;
    }
    public static class PrototypeSaveCodec
    {
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings { MissingMemberHandling = MissingMemberHandling.Error, MaxDepth = 32, TypeNameHandling = TypeNameHandling.None };
        public static string Encode(PrototypeSessionSnapshot snapshot, string signature, DateTimeOffset timestamp)
        {
            string body = JsonConvert.SerializeObject(snapshot, Formatting.None, Settings);
            return JsonConvert.SerializeObject(new PrototypeSaveEnvelope { schema = 2, contentSignature = signature, runId = snapshot.runId, commitSequence = snapshot.commitSequence, savedUtc = timestamp.ToUniversalTime().ToString("O"), bodyLength = Encoding.UTF8.GetByteCount(body), checksum = PrototypeContentSignature.Hash(body), body = body }, Formatting.Indented, Settings);
        }
        public static PrototypeSessionSnapshot Decode(string json, string signature, string runId, out DateTimeOffset timestamp)
        {
            var e = JsonConvert.DeserializeObject<PrototypeSaveEnvelope>(json, Settings) ?? throw new FormatException("Missing header.");
            if (e.schema != 2 || e.contentSignature != signature) throw new NotSupportedException("Incompatible save version or content.");
            if (e.runId != runId || e.commitSequence <= 0 || !DateTimeOffset.TryParse(e.savedUtc, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.RoundtripKind, out timestamp) || e.bodyLength != Encoding.UTF8.GetByteCount(e.body) || e.checksum != PrototypeContentSignature.Hash(e.body)) throw new FormatException("Invalid save integrity.");
            var snapshot = JsonConvert.DeserializeObject<PrototypeSessionSnapshot>(e.body, Settings) ?? throw new FormatException("Missing body.");
            if (snapshot.runId != runId || snapshot.commitSequence != e.commitSequence) throw new FormatException("Header/body mismatch.");
            return snapshot;
        }
    }
}
