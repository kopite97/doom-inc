using System;
using System.Collections.Generic;
using UnityEngine;
namespace DoomInc.Prototype
{
    public static class PrototypeSessionRestorer
    {
        public static PrototypeSession Restore(PrototypeDefinitionCatalog catalog, PrototypeSessionSnapshot snapshot, long generation)
        {
            if (snapshot == null || snapshot.mapId != catalog.Map.DefinitionId || snapshot.width != catalog.Map.Width || snapshot.height != catalog.Map.Height || snapshot.nextId < 1 || snapshot.nextId == long.MaxValue || snapshot.commitSequence <= 0 || snapshot.gameSeconds < 0 || double.IsNaN(snapshot.gameSeconds) || double.IsInfinity(snapshot.gameSeconds) || snapshot.entities == null || snapshot.blockedCells == null) throw new FormatException("Invalid session header.");
            var candidate = new PrototypeSession(catalog, snapshot.runId, generation);
            try
            {
                var cells = new HashSet<int>();
                foreach (int cell in snapshot.blockedCells)
                { if (cell < 0 || cell >= snapshot.width * snapshot.height || !cells.Add(cell)) throw new FormatException("Invalid terrain."); candidate.Commands.SetTerrain(candidate.Map.CellAt(cell), true); }
                var ids = new HashSet<long>();
                foreach (var e in snapshot.entities)
                {
                    if (e == null || e.id <= 0 || e.id >= snapshot.nextId || !ids.Add(e.id) || string.IsNullOrWhiteSpace(e.definitionId) || !Enum.IsDefined(typeof(SpatialKind), e.kind)) throw new FormatException("Invalid entity ID or kind.");
                    var bounds = new RectInt(e.x, e.y, e.width, e.height);
                    if (!candidate.Map.IsInside(bounds)) throw new FormatException("Invalid bounds.");
                    if ((SpatialKind)e.kind != SpatialKind.Facility && (e.width != 1 || e.height != 1)) throw new FormatException("Invalid footprint.");
                    if ((SpatialKind)e.kind != SpatialKind.Creature && (SpatialKind)e.kind != SpatialKind.Character && (e.hasGoal || e.targetId != 0 || e.movementStatus != 0)) throw new FormatException("Invalid movement owner.");
                }
                // Static occupancy first: never accept a creature hidden inside a restored obstacle.
                foreach (var e in snapshot.entities)
                    if ((SpatialKind)e.kind == SpatialKind.Facility) candidate.Facilities.Add(new FacilityRuntimeState(catalog.Facilities[e.definitionId], e.id, e.value), new RectInt(e.x, e.y, e.width, e.height));
                    else if ((SpatialKind)e.kind == SpatialKind.NaturalObject) { if (e.value < 0 || e.value > catalog.Naturals[e.definitionId].InitialQuantity) throw new FormatException("Invalid natural state."); candidate.RestoreNatural(e.id, e.definitionId, new MapCell(e.x, e.y)); candidate.FindNatural(e.id).Remaining = e.value; }
                foreach (var e in snapshot.entities)
                    if ((SpatialKind)e.kind == SpatialKind.Creature) candidate.Creatures.Add(new CreatureRuntimeState(catalog.Creatures[e.definitionId], e.id, CreatureStatFactory.Restore(catalog.Creatures[e.definitionId], new BaseStatValues(e.maximumHealth, e.speed), e.traitId), e.value), new MapCell(e.x, e.y));
                    else if ((SpatialKind)e.kind == SpatialKind.Character)
                    {
                        var c = catalog.Cultivation ?? throw new FormatException("Unexpected character.");
                        var definition = e.definitionId == c.Protagonist.DefinitionId ? c.Protagonist : e.definitionId == c.Assistant.DefinitionId ? c.Assistant : throw new FormatException("Unknown character.");
                        if (e.traitId != "") throw new FormatException("Unsupported character trait.");
                        var character = new CharacterRuntimeState(e.id, definition, new BaseStatValues(e.maximumHealth,e.speed), e.value, e.harvestRate, e.cultivationRate);
                        if (character.Work != null)
                        {
                            if (!Enum.IsDefined(typeof(AssistantActivity), e.activity) || !Enum.IsDefined(typeof(CultivationWaitReason), e.waitReason) || !FirstCultivationSnapshot.Finite(e.harvestProgress) || e.harvestProgress < 0 || e.harvestProgress >= 1) throw new FormatException("Invalid assistant work.");
                            character.Work.CycleId = e.cycleId; character.Work.SourceId = e.sourceId; character.Work.Activity = (AssistantActivity)e.activity; character.Work.WaitReason = (CultivationWaitReason)e.waitReason; character.Work.HarvestProgress = e.harvestProgress;
                        }
                        else if (e.cycleId != 0 || e.sourceId != 0 || e.activity != 0 || e.waitReason != 0 || e.harvestProgress != 0) throw new FormatException("Protagonist cannot work.");
                        candidate.Characters.Add(character, new MapCell(e.x,e.y));
                    }
                foreach (var e in snapshot.entities)
                    if ((SpatialKind)e.kind == SpatialKind.Creature || (SpatialKind)e.kind == SpatialKind.Character)
                    {
                        if ((!e.hasGoal && e.targetId != 0) || (e.targetId != 0 && candidate.Map.Find(e.targetId) == null)) throw new FormatException("Dangling target.");
                        if ((SpatialKind)e.kind == SpatialKind.Creature) candidate.Creatures.RestoreIntent(e.id, (MovementStatus)e.movementStatus, e.hasGoal, new MapCell(e.goalX, e.goalY), e.targetId);
                        else
                        {
                            if (e.sourceId != 0 && candidate.FindNatural(e.sourceId) == null) throw new FormatException("Missing work source.");
                            candidate.Characters.RestoreIntent(e.id, (MovementStatus)e.movementStatus, e.hasGoal, new MapCell(e.goalX,e.goalY), e.targetId);
                        }
                    }
                if ((catalog.Cultivation == null) != (snapshot.firstCultivation == null)) throw new FormatException("Missing first cultivation state.");
                snapshot.firstCultivation?.Restore(candidate, ids, snapshot.nextId);
                candidate.NextId = snapshot.nextId; candidate.CommitSequence = snapshot.commitSequence; candidate.GameSeconds = snapshot.gameSeconds; candidate.Paused = snapshot.paused; return candidate;
            }
            catch { candidate.Dispose(); throw; }
        }
    }
}
