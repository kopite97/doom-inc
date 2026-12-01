using System;
using System.Collections.Generic;
using Newtonsoft.Json;
namespace DoomInc.Prototype
{
    [Serializable, JsonObject(ItemRequired = Required.Always)]
    public sealed class FirstCultivationSnapshot
    {
        public int randomVersion, dialogueLine;
        public uint birthRandom, ambientRandom;
        public string dialogueId;
        public bool meetingComplete, guideComplete, tutorialEnabled, firstBirthComplete, birthNotificationVisible;
        [JsonProperty(Required = Required.AllowNull)] public PortableCycleSnapshot cycle;
        public List<PrototypeItemSnapshot> items = new List<PrototypeItemSnapshot>();
        public static FirstCultivationSnapshot Capture(PrototypeSession s)
        {
            if (s.Progress == null) return null;
            var p = s.Progress;
            var result = new FirstCultivationSnapshot { randomVersion = PrototypeRandomState.AlgorithmVersion, birthRandom = s.BirthRandom.State, ambientRandom = s.AmbientRandom.State, dialogueId = p.DialogueId, dialogueLine = p.DialogueLine, meetingComplete = p.MeetingComplete, guideComplete = p.GuideComplete, tutorialEnabled = p.TutorialEnabled, firstBirthComplete = p.FirstBirthComplete, birthNotificationVisible = p.BirthNotificationVisible };
            var c = s.Cycle;
            if (c != null) result.cycle = new PortableCycleSnapshot { id = c.Id, assistantId = c.AssistantId, itemId = c.ItemId, reservedCost = c.ReservedCost, consumed = c.Consumed, progress = c.Progress, bornId = c.BornId, phase = (int)c.Phase };
            foreach (var i in s.Items.States) result.items.Add(new PrototypeItemSnapshot { id = i.Id, resourceId = i.ResourceId, quantity = i.Quantity, location = (int)i.Location, x = i.Cell.X, y = i.Cell.Y, ownerId = i.OwnerId, cycleId = i.CycleId });
            result.items.Sort((a,b) => a.id.CompareTo(b.id)); return result;
        }
        internal void Restore(PrototypeSession s, HashSet<long> ids, long nextId)
        {
            var d = s.Catalog.Cultivation;
            if (d == null || randomVersion != PrototypeRandomState.AlgorithmVersion || items == null || dialogueId == null || s.Characters.Count != 2 || dialogueLine < 0) throw new FormatException("Invalid first cultivation header.");
            s.BirthRandom = new PrototypeRandomState(birthRandom); s.AmbientRandom = new PrototypeRandomState(ambientRandom);
            s.Progress = new FirstCultivationProgressState { DialogueId = dialogueId, DialogueLine = dialogueLine, MeetingComplete = meetingComplete, GuideComplete = guideComplete, TutorialEnabled = tutorialEnabled, FirstBirthComplete = firstBirthComplete, BirthNotificationVisible = birthNotificationVisible };
            var dialogue = s.Dialogue.Current;
            if ((dialogue == null && dialogueLine != 0) || (dialogue != null && dialogueLine >= dialogue.Lines.Count) || (!meetingComplete && dialogue != d.Meeting) || (meetingComplete && dialogue == d.Meeting) || (dialogue == d.Guide && (!tutorialEnabled || guideComplete || !meetingComplete))) throw new FormatException("Invalid dialogue progression.");
            var assistant = s.Characters.FindRole(CharacterRole.Assistant);
            if (assistant == null || s.Characters.FindRole(CharacterRole.Protagonist) == null) throw new FormatException("Missing character role.");
            if (cycle != null)
            {
                CheckId(cycle.id, ids, nextId);
                if (cycle.assistantId != assistant.Id || assistant.Work.CycleId != cycle.id || !Enum.IsDefined(typeof(PortableCultivationPhase), cycle.phase) || !Finite(cycle.progress) || cycle.progress < 0 || cycle.progress > d.WorkRequired || !meetingComplete || dialogue != null) throw new FormatException("Invalid cycle.");
                s.Cycle = new PortableCultivationState { Id = cycle.id, AssistantId = cycle.assistantId, ItemId = cycle.itemId, ReservedCost = cycle.reservedCost, Consumed = cycle.consumed, Progress = cycle.progress, BornId = cycle.bornId, Phase = (PortableCultivationPhase)cycle.phase };
            }
            else if (assistant.Work.CycleId != 0 || assistant.Work.SourceId != 0 || assistant.Work.HarvestProgress != 0 || assistant.Work.WaitReason != CultivationWaitReason.None || assistant.Work.Activity != AssistantActivity.Idle || firstBirthComplete) throw new FormatException("Orphan assistant work.");
            foreach (var item in items)
            {
                if (item == null) throw new FormatException("Missing item."); CheckId(item.id, ids, nextId);
                if ((PrototypeItemLocation)item.location == PrototypeItemLocation.PortableTool && (cycle == null || item.ownerId != assistant.Id || item.cycleId != cycle.id || item.id != cycle.itemId || item.resourceId != d.Biomass.DefinitionId || cycle.consumed)) throw new FormatException("Invalid tool item owner.");
                s.Items.Add(new PrototypeItemState(item.id, item.resourceId, item.quantity, (PrototypeItemLocation)item.location, new MapCell(item.x, item.y), item.ownerId, item.cycleId));
            }
            if (cycle != null)
            {
                bool complete = s.Cycle.Phase == PortableCultivationPhase.Complete;
                var item = s.Items.Find(cycle.itemId);
                if (s.Cycle.Phase == PortableCultivationPhase.Collecting)
                {
                    if (cycle.consumed || cycle.progress != 0 || cycle.bornId != 0 || cycle.reservedCost != d.Creature.HoldingCost || (cycle.itemId != 0 && (item == null || item.Quantity >= d.MaterialCost || item.Location != PrototypeItemLocation.PortableTool))) throw new FormatException("Invalid collecting state.");
                    if (assistant.Work.Activity != AssistantActivity.FindingMaterial && assistant.Work.Activity != AssistantActivity.Moving && assistant.Work.Activity != AssistantActivity.Harvesting) throw new FormatException("Invalid collecting activity.");
                    var source = s.FindNatural(assistant.Work.SourceId);
                    if (assistant.Work.Activity == AssistantActivity.FindingMaterial ? assistant.Work.SourceId != 0 : source == null || source.Definition.Resource != d.Biomass) throw new FormatException("Invalid collecting source.");
                    if (assistant.Movement.HasGoal && (source == null || assistant.Movement.TargetId != source.Id || Distance(assistant.Movement.Goal, s.Map.Find(source.Id).Cell) != 1)) throw new FormatException("Invalid work movement.");
                    if (assistant.Work.Activity == AssistantActivity.Harvesting && (assistant.Movement.HasGoal || Distance(s.Map.Find(assistant.Id).Cell, s.Map.Find(source.Id).Cell) != 1)) throw new FormatException("Invalid harvest position.");
                }
                else
                {
                    if (!cycle.consumed || cycle.itemId != 0 || assistant.Work.SourceId != 0 || assistant.Work.HarvestProgress != 0 || assistant.Movement.HasGoal) throw new FormatException("Invalid consumed state.");
                    if (complete ? cycle.progress != d.WorkRequired || cycle.reservedCost != 0 || s.Creatures.Find(cycle.bornId)?.Definition != d.Creature || assistant.Work.Activity != AssistantActivity.Complete : cycle.bornId != 0 || cycle.reservedCost != d.Creature.HoldingCost || (assistant.Work.Activity != AssistantActivity.Cultivating && assistant.Work.Activity != AssistantActivity.WaitingForBirth)) throw new FormatException("Invalid birth state.");
                }
                if (firstBirthComplete != complete || (birthNotificationVisible && !complete) || (complete && !guideComplete) || s.HoldingCost + cycle.reservedCost > d.HoldingLimit) throw new FormatException("Invalid completion or holding cost.");
            }
            else if (birthNotificationVisible) throw new FormatException("Birth without cycle.");
        }
        private static void CheckId(long id, HashSet<long> ids, long nextId) { if (id <= 0 || id >= nextId || !ids.Add(id)) throw new FormatException("Duplicate or invalid execution ID."); }
        private static int Distance(MapCell a, MapCell b) => Math.Abs(a.X-b.X)+Math.Abs(a.Y-b.Y);
        internal static bool Finite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);
    }
    [Serializable, JsonObject(ItemRequired = Required.Always)]
    public sealed class PortableCycleSnapshot
    { public long id, assistantId, itemId, bornId; public int reservedCost, phase; public bool consumed; public double progress; }
    [Serializable, JsonObject(ItemRequired = Required.Always)]
    public sealed class PrototypeItemSnapshot
    { public long id, ownerId, cycleId; public string resourceId; public int quantity, location, x, y; }
}
