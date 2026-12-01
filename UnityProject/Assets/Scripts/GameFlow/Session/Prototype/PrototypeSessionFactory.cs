using System;
namespace DoomInc.Prototype
{
    public static class PrototypeSessionFactory
    {
        public static PrototypeSession Create(PrototypeDefinitionCatalog catalog, long generation, PrototypeStartRequest start = null)
        {
            var session = new PrototypeSession(catalog, Guid.NewGuid().ToString("N"), generation);
            try
            {
                foreach (var p in catalog.Map.Placements) session.AddNatural(p.definitionId, new MapCell(p.x, p.y));
                if (catalog.Cultivation != null)
                {
                    var d = catalog.Cultivation;
                    start = start ?? PrototypeStartRequest.FromDefinition(d, true, (uint)(Guid.NewGuid().GetHashCode() | 1));
                    session.BirthRandom = new PrototypeRandomState(start.BirthSeed);
                    session.Progress = new FirstCultivationProgressState { TutorialEnabled = start.TutorialEnabled, DialogueId = d.Meeting.DefinitionId };
                    var clearing = catalog.Map.Clearing; int x = clearing.x + clearing.width / 2, y = clearing.y + clearing.height / 2;
                    session.Characters.Add(new CharacterRuntimeState(session.Allocate(), d.Protagonist, d.Protagonist.BaseStats, d.Protagonist.BaseStats.maximumHealth, d.Protagonist.HarvestRate, d.Protagonist.CultivationRate), new MapCell(x - 2, y));
                    session.Characters.Add(new CharacterRuntimeState(session.Allocate(), d.Assistant, start.AssistantStats, start.AssistantStats.maximumHealth, start.HarvestRate, start.CultivationRate), new MapCell(x, y));
                    if (d.InitialWood > 0) session.Items.Add(new PrototypeItemState(session.Allocate(), d.Wood.DefinitionId, d.InitialWood, PrototypeItemLocation.Ground, new MapCell(x - 1, y - 2)));
                    if (d.InitialStone > 0) session.Items.Add(new PrototypeItemState(session.Allocate(), d.Stone.DefinitionId, d.InitialStone, PrototypeItemLocation.Ground, new MapCell(x + 1, y - 2)));
                }
                return session;
            }
            catch { session.Dispose(); throw; }
        }
    }
}
