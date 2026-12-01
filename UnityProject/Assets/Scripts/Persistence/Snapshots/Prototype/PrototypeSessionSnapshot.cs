using System;
using System.Collections.Generic;
using Newtonsoft.Json;
namespace DoomInc.Prototype
{
    [Serializable, JsonObject(ItemRequired = Required.Always)]
    public sealed class PrototypeSessionSnapshot
    {
        public string runId, mapId;
        public long commitSequence, nextId;
        public double gameSeconds;
        public bool paused;
        public int width, height;
        public List<int> blockedCells = new List<int>();
        public List<PrototypeEntitySnapshot> entities = new List<PrototypeEntitySnapshot>();
        [JsonProperty(Required = Required.AllowNull)] public FirstCultivationSnapshot firstCultivation;
        public static PrototypeSessionSnapshot Capture(PrototypeSession session)
        {
            if (session.Disposed || session.Loading) throw new InvalidOperationException("Session cannot be captured.");
            var result = new PrototypeSessionSnapshot { runId = session.RunId, mapId = session.Catalog.Map.DefinitionId, commitSequence = checked(session.CommitSequence + 1), nextId = session.NextId, gameSeconds = session.GameSeconds, paused = session.Paused, width = session.Map.Width, height = session.Map.Height };
            for (int i = 0; i < result.width * result.height; i++) if (session.Map.IsTerrainBlocked(session.Map.CellAt(i))) result.blockedCells.Add(i);
            foreach (var s in session.Creatures.States)
            {
                var m = s.Movement; var e = Entry(session, s.Id, s.Definition.DefinitionId, s.CurrentHealth);
                e.maximumHealth = s.Stats.BirthValues.maximumHealth; e.speed = s.Stats.BirthValues.movementSpeed; e.traitId = s.Stats.TraitId;
                e.movementStatus = (int)m.Status; e.hasGoal = m.HasGoal; e.goalX = m.Goal.X; e.goalY = m.Goal.Y; e.targetId = m.TargetId; result.entities.Add(e);
            }
            foreach (var s in session.Facilities.States) result.entities.Add(Entry(session, s.Id, s.Definition.DefinitionId, s.CurrentDurability));
            foreach (var s in session.Naturals) result.entities.Add(Entry(session, s.Id, s.Definition.DefinitionId, s.Remaining));
            foreach (var s in session.Characters.States)
            {
                var e = Entry(session, s.Id, s.Definition.DefinitionId, s.Health.Current); var m = s.Movement;
                e.maximumHealth = s.Stats.BirthValues.maximumHealth; e.speed = s.Stats.BirthValues.movementSpeed;
                e.harvestRate = s.HarvestRate; e.cultivationRate = s.CultivationRate;
                e.movementStatus = (int)m.Status; e.hasGoal = m.HasGoal; e.goalX = m.Goal.X; e.goalY = m.Goal.Y; e.targetId = m.TargetId;
                if (s.Work != null) { e.cycleId = s.Work.CycleId; e.sourceId = s.Work.SourceId; e.activity = (int)s.Work.Activity; e.waitReason = (int)s.Work.WaitReason; e.harvestProgress = s.Work.HarvestProgress; }
                result.entities.Add(e);
            }
            result.firstCultivation = FirstCultivationSnapshot.Capture(session);
            result.entities.Sort((a, b) => a.id.CompareTo(b.id)); return result;
        }
        private static PrototypeEntitySnapshot Entry(PrototypeSession session, long id, string definition, int value)
        {
            var p = session.Map.Find(id); return new PrototypeEntitySnapshot { id = id, definitionId = definition, kind = (int)p.Kind, x = p.Bounds.x, y = p.Bounds.y, width = p.Bounds.width, height = p.Bounds.height, value = value };
        }
    }
    [Serializable, JsonObject(ItemRequired = Required.Always)]
    public sealed class PrototypeEntitySnapshot
    {
        public long id, targetId;
        public string definitionId;
        public int kind, x, y, width, height, value, movementStatus, goalX, goalY;
        public bool hasGoal;
        public int maximumHealth, activity, waitReason;
        public float speed, harvestRate, cultivationRate;
        public string traitId = "";
        public long cycleId, sourceId;
        public double harvestProgress;
    }
}
