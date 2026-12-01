using System;
using System.Collections.Generic;
using UnityEngine;
namespace DoomInc.Prototype
{
    public enum FirstCultivationResult { Accepted, AlreadyStarted, Complete, Unavailable, NoMaterial, HoldingLimit }
    public sealed class PortableCultivationCommands
    {
        private readonly PrototypeSession session;
        private readonly List<long> candidates = new List<long>();
        private readonly HashSet<long> failedSources = new HashSet<long>();
        private readonly HashSet<MapCell> failedGoals = new HashSet<MapCell>();
        private long failedVersion = -1;
        public PortableCultivationCommands(PrototypeSession session) { this.session = session; }
        public FirstCultivationResult Start(long assistantId)
        {
            var d = session.Catalog.Cultivation; var assistant = session.Characters.Find(assistantId);
            if (session.Disposed || session.Loading || d == null || assistant?.Work == null || assistant.Health.Current == 0 || session.Progress == null || !session.Progress.MeetingComplete || session.Dialogue.Current != null) return FirstCultivationResult.Unavailable;
            if (session.Cycle != null) return session.Cycle.Phase == PortableCultivationPhase.Complete ? FirstCultivationResult.Complete : FirstCultivationResult.AlreadyStarted;
            if (session.HoldingCost + d.Creature.HoldingCost > d.HoldingLimit) return FirstCultivationResult.HoldingLimit;
            long available = 0;
            foreach (var n in session.Naturals) if (n.Definition.Resource == d.Biomass) available += n.Remaining;
            if (available < d.MaterialCost) return FirstCultivationResult.NoMaterial;
            var cycle = new PortableCultivationState { Id = session.Allocate(), AssistantId = assistantId, ReservedCost = d.Creature.HoldingCost };
            session.Cycle = cycle; assistant.Work.CycleId = cycle.Id; assistant.Work.Activity = AssistantActivity.FindingMaterial;
            return FirstCultivationResult.Accepted;
        }
        internal void Advance(CharacterRuntimeState assistant, double seconds)
        {
            var cycle = session.Cycle; var d = session.Catalog.Cultivation; var work = assistant.Work;
            if (cycle == null || cycle.AssistantId != assistant.Id || cycle.Phase == PortableCultivationPhase.Complete || session.SimulationPaused || session.Disposed) return;
            if (assistant.Health.Current == 0) { work.WaitReason = CultivationWaitReason.Unavailable; return; }
            if (cycle.Phase == PortableCultivationPhase.Cultivating)
            {
                work.Activity = AssistantActivity.Cultivating; work.WaitReason = CultivationWaitReason.None;
                cycle.Progress = Math.Min(d.WorkRequired, cycle.Progress + seconds * assistant.CultivationRate);
                if (cycle.Progress >= d.WorkRequired) TryBirth(assistant);
                return;
            }
            int collected = session.Items.Find(cycle.ItemId)?.Quantity ?? 0;
            if (collected == d.MaterialCost) { BeginCultivation(assistant); return; }
            var source = session.FindNatural(work.SourceId);
            if (source == null || source.Remaining <= 0)
            {
                work.RetrySeconds -= seconds;
                if (work.RetrySeconds > 0) return;
                work.RetrySeconds = .5; FindSource(assistant); return;
            }
            if (assistant.Movement.Status == MovementStatus.Unreachable)
            { failedGoals.Add(assistant.Movement.Goal); session.Characters.Cancel(assistant.Id); work.SourceId = 0; work.Activity = AssistantActivity.FindingMaterial; work.WaitReason = CultivationWaitReason.NoPath; work.RetrySeconds = .5; return; }
            if (assistant.Movement.HasGoal) { work.Activity = AssistantActivity.Moving; return; }
            var position = session.Map.Find(assistant.Id).Cell; var target = session.Map.Find(source.Id).Cell;
            if (Math.Abs(position.X - target.X) + Math.Abs(position.Y - target.Y) != 1)
            { work.SourceId = 0; work.Activity = AssistantActivity.FindingMaterial; return; }
            work.Activity = AssistantActivity.Harvesting; work.WaitReason = CultivationWaitReason.None;
            work.HarvestProgress += seconds * assistant.HarvestRate;
            int amount = (int)Math.Min(Math.Min(Math.Floor(work.HarvestProgress), source.Remaining), d.MaterialCost - collected);
            if (amount <= 0) return;
            var item = session.Items.Find(cycle.ItemId);
            if (item == null)
            {
                long id = session.Allocate(); item = new PrototypeItemState(id, d.Biomass.DefinitionId, amount, PrototypeItemLocation.PortableTool, position, assistant.Id, cycle.Id);
                session.Items.Add(item); cycle.ItemId = id;
            }
            else item.Quantity += amount;
            source.Remaining -= amount; work.HarvestProgress -= amount;
            if (source.Remaining == 0) work.HarvestProgress = 0;
            if (item.Quantity == d.MaterialCost) BeginCultivation(assistant);
        }
        private void FindSource(CharacterRuntimeState assistant)
        {
            var work = assistant.Work; var point = session.Map.Find(assistant.Id).Cell.Center;
            if (failedVersion != session.Map.TraversalVersion) { failedSources.Clear(); failedGoals.Clear(); failedVersion = session.Map.TraversalVersion; }
            session.Map.Index.QueryRect(new Rect(0, 0, session.Map.Width, session.Map.Height), candidates, SpatialKind.NaturalObject);
            candidates.Sort((a,b) => { int distance = (session.Map.Find(a).Center-point).sqrMagnitude.CompareTo((session.Map.Find(b).Center-point).sqrMagnitude); return distance != 0 ? distance : a.CompareTo(b); });
            bool any = false;
            foreach (long id in candidates)
            {
                var source = session.FindNatural(id);
                if (source.Definition.Resource != session.Catalog.Cultivation.Biomass || source.Remaining <= 0) continue;
                any = true; if (failedSources.Contains(id)) continue;
                var origin = session.Map.Find(id).Cell;
                // Four work cells, nearest first. A* owns reachability and its normal budget.
                var goals = new[] { new MapCell(origin.X-1,origin.Y), new MapCell(origin.X+1,origin.Y), new MapCell(origin.X,origin.Y-1), new MapCell(origin.X,origin.Y+1) };
                Array.Sort(goals, (a,b) => (a.Center-point).sqrMagnitude.CompareTo((b.Center-point).sqrMagnitude));
                foreach (var goal in goals)
                {
                    if (!session.Map.IsWalkable(goal) || failedGoals.Contains(goal)) continue;
                    work.SourceId = id; work.WaitReason = CultivationWaitReason.None;
                    session.Characters.RequestMove(assistant.Id, goal, id); work.Activity = AssistantActivity.Moving; return;
                }
                failedSources.Add(id);
            }
            work.SourceId = 0; work.Activity = AssistantActivity.FindingMaterial;
            work.WaitReason = any ? CultivationWaitReason.NoPath : CultivationWaitReason.NoMaterial;
        }
        private void BeginCultivation(CharacterRuntimeState assistant)
        {
            var cycle = session.Cycle;
            session.Items.Consume(cycle.ItemId, session.Catalog.Cultivation.MaterialCost);
            cycle.ItemId = 0; cycle.Consumed = true; cycle.Phase = PortableCultivationPhase.Cultivating;
            assistant.Work.SourceId = 0; assistant.Work.HarvestProgress = 0; assistant.Work.Activity = AssistantActivity.Cultivating; assistant.Work.WaitReason = CultivationWaitReason.None;
            session.Characters.Cancel(assistant.Id);
        }
        private void TryBirth(CharacterRuntimeState assistant)
        {
            var cycle = session.Cycle; var d = session.Catalog.Cultivation; var origin = session.Map.Find(assistant.Id).Cell;
            assistant.Work.Activity = AssistantActivity.WaitingForBirth;
            for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++)
            {
                if (x == 0 && y == 0) continue;
                var cell = new MapCell(origin.X + x, origin.Y + y);
                if (!session.Map.IsWalkable(cell)) continue;
                bool occupied = false;
                foreach (var entry in session.Map.Entries) if (entry.Bounds.Contains(new Vector2Int(cell.X,cell.Y))) { occupied = true; break; }
                if (occupied) continue;
                long id = session.NextId;
                if (id <= 0 || id == long.MaxValue) throw new InvalidOperationException("Entity IDs exhausted.");
                var random = new PrototypeRandomState(session.BirthRandom.State);
                var stats = CreatureStatFactory.Generate(d.Creature, random.NextUnit);
                var creature = new CreatureRuntimeState(d.Creature, id, stats, stats.BirthValues.maximumHealth);
                session.Creatures.Add(creature, cell);
                session.NextId = id + 1; session.BirthRandom.Commit(random.State);
                cycle.BornId = id; cycle.ReservedCost = 0; cycle.Phase = PortableCultivationPhase.Complete;
                assistant.Work.Activity = AssistantActivity.Complete; assistant.Work.WaitReason = CultivationWaitReason.None;
                session.Progress.FirstBirthComplete = true; session.Progress.GuideComplete = true; session.Progress.BirthNotificationVisible = true;
                return;
            }
            assistant.Work.WaitReason = CultivationWaitReason.NoBirthCell;
        }
    }
}
