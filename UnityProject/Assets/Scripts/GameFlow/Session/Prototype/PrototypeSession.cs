using System;
using System.Collections.Generic;
using UnityEngine;
namespace DoomInc.Prototype
{
    public sealed class PrototypeSession : IDisposable
    {
        private readonly Dictionary<long, NaturalObjectState> naturals = new Dictionary<long, NaturalObjectState>();
        public string RunId { get; }
        public long Generation { get; }
        public long NextId { get; internal set; } = 1;
        public long CommitSequence { get; internal set; }
        public double GameSeconds { get; internal set; }
        public bool Paused { get; set; }
        public bool Loading { get; set; }
        public bool Disposed { get; private set; }
        public CharacterManager Characters { get; }
        public PrototypeItemManager Items { get; }
        public PortableCultivationCommands Cultivation { get; }
        public PortableCultivationState Cycle { get; internal set; }
        public FirstCultivationProgressState Progress { get; internal set; }
        public Dialogue Dialogue { get; }
        public PrototypeRandomState BirthRandom { get; internal set; } = new PrototypeRandomState(1);
        public PrototypeRandomState AmbientRandom { get; internal set; } = new PrototypeRandomState(17191);
        public bool SimulationPaused => Paused || Loading || (Progress != null && Progress.DialogueId.Length > 0);
        public PrototypeDefinitionCatalog Catalog { get; }
        public MapSpatialState Map { get; }
        public MapSpatialCommands Commands { get; }
        public CreatureManager Creatures { get; }
        public FacilityManager Facilities { get; }
        public PathRequestManager Paths { get; }
        public IEnumerable<NaturalObjectState> Naturals => naturals.Values;
        public PrototypeSession(PrototypeDefinitionCatalog catalog, string runId, long generation)
        {
            if (!Guid.TryParseExact(runId, "N", out _)) throw new ArgumentException("Invalid run ID.");
            Catalog = catalog; RunId = runId; Generation = generation;
            Map = new MapSpatialState(catalog.Map.Width, catalog.Map.Height);
            Commands = new MapSpatialCommands(Map, area => (Creatures != null && Creatures.Protects(area)) || (Characters != null && Characters.Protects(area)));
            Paths = new PathRequestManager(Map, generation);
            Creatures = new CreatureManager(Map, Commands, Paths); Facilities = new FacilityManager(Commands);
            Characters = new CharacterManager(this); Items = new PrototypeItemManager(this); Cultivation = new PortableCultivationCommands(this); Dialogue = new Dialogue(this);
        }
        internal long Allocate() { if (Disposed || NextId <= 0 || NextId == long.MaxValue) throw new InvalidOperationException("Session unavailable."); return NextId++; }
        public NaturalObjectState FindNatural(long id) => naturals.TryGetValue(id, out var value) ? value : null;
        public int HoldingCost { get { int total = 0; foreach (var c in Creatures.States) total = checked(total + c.Definition.HoldingCost); return total; } }
        public long AddCreature(string definition, MapCell cell)
        { long id = Allocate(); var d = Catalog.Creatures[definition]; Creatures.Add(new CreatureRuntimeState(d, id, d.MaximumHealth), cell); return id; }
        public long AddFacility(string definition, RectInt bounds)
        { long id = Allocate(); var d = Catalog.Facilities[definition]; Facilities.Add(new FacilityRuntimeState(d, id, d.MaximumDurability), bounds); return id; }
        public long AddNatural(string definition, MapCell cell)
        { long id = Allocate(); RestoreNatural(id, definition, cell); return id; }
        internal void RestoreNatural(long id, string definition, MapCell cell)
        {
            var d = Catalog.Naturals[definition];
            Commands.Add(new SpatialEntry(id, SpatialKind.NaturalObject, new RectInt(cell.X, cell.Y, 1, 1), d.BlocksMovement));
            naturals.Add(id, new NaturalObjectState(id, d));
        }
        public void Remove(long id)
        {
            var e = Map.Find(id); if (e == null) return;
            foreach (var creature in Creatures.States) if (creature.Movement.TargetId == id) Creatures.Cancel(creature.Id);
            foreach (var character in Characters.States)
            {
                if (character.Movement.TargetId == id) Characters.Cancel(character.Id);
                if (character.Work != null && character.Work.SourceId == id)
                {
                    character.Work.SourceId = 0; character.Work.HarvestProgress = 0;
                    character.Work.Activity = AssistantActivity.FindingMaterial;
                    character.Work.WaitReason = CultivationWaitReason.NoMaterial;
                }
            }
            if (e.Kind == SpatialKind.Creature) Creatures.Remove(id);
            else if (e.Kind == SpatialKind.Character) Characters.Remove(id);
            else if (e.Kind == SpatialKind.Facility) Facilities.Remove(id);
            else { Commands.Remove(id); naturals.Remove(id); }
        }
        public void Dispose()
        {
            if (Disposed) return; Disposed = true;
            var ids = new List<long>(Map.Count); foreach (var entry in Map.Entries) ids.Add(entry.Id);
            foreach (long id in ids) Remove(id);
            Items.Clear(); Paths.Stop(); Commands.Close();
        }
    }
}
