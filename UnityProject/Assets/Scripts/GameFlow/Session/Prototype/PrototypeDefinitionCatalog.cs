using System;
using System.Collections.Generic;
namespace DoomInc.Prototype
{
    public sealed class PrototypeDefinitionCatalog
    {
        public PrototypeMapDefinition Map { get; }
        public PortableCultivationDefinition Cultivation { get; }
        public IReadOnlyDictionary<string, PrototypeResourceDefinition> Resources => resources;
        private readonly Dictionary<string, PrototypeResourceDefinition> resources = new Dictionary<string, PrototypeResourceDefinition>(StringComparer.Ordinal);
        public IReadOnlyDictionary<string, CreatureBalanceDefinition> Creatures => creatures;
        public IReadOnlyDictionary<string, FacilityBalanceDefinition> Facilities => facilities;
        public IReadOnlyDictionary<string, NaturalObjectDefinition> Naturals => naturals;
        private readonly Dictionary<string, CreatureBalanceDefinition> creatures = new Dictionary<string, CreatureBalanceDefinition>(StringComparer.Ordinal);
        private readonly Dictionary<string, FacilityBalanceDefinition> facilities = new Dictionary<string, FacilityBalanceDefinition>(StringComparer.Ordinal);
        private readonly Dictionary<string, NaturalObjectDefinition> naturals = new Dictionary<string, NaturalObjectDefinition>(StringComparer.Ordinal);
        public PrototypeDefinitionCatalog(PrototypeMapDefinition map, IEnumerable<CreatureBalanceDefinition> creatures, IEnumerable<FacilityBalanceDefinition> facilities, IEnumerable<NaturalObjectDefinition> naturals, PortableCultivationDefinition cultivation = null)
        {
            Map = map ?? throw new ArgumentNullException(nameof(map)); map.Validate();
            var ids = new HashSet<string>(StringComparer.Ordinal) { map.DefinitionId };
            foreach (var d in creatures) { d.Validate(); if (!ids.Add(d.DefinitionId)) throw new ArgumentException("Duplicate definition."); this.creatures.Add(d.DefinitionId, d); }
            foreach (var d in facilities) { d.Validate(); if (!ids.Add(d.DefinitionId)) throw new ArgumentException("Duplicate definition."); this.facilities.Add(d.DefinitionId, d); }
            foreach (var d in naturals) { d.Validate(); if (!ids.Add(d.DefinitionId)) throw new ArgumentException("Duplicate definition."); this.naturals.Add(d.DefinitionId, d); }
            Cultivation = cultivation;
            if (cultivation != null)
            {
                cultivation.Validate();
                if (!this.creatures.TryGetValue(cultivation.Creature.DefinitionId, out var definition) || definition != cultivation.Creature) throw new ArgumentException("Missing cultivation creature.");
                foreach (var resource in new[] { cultivation.Biomass, cultivation.Wood, cultivation.Stone }) resources.Add(resource.DefinitionId, resource);
                foreach (var natural in this.naturals.Values) if (natural.Resource != null && (!resources.TryGetValue(natural.Resource.DefinitionId, out var resource) || resource != natural.Resource)) throw new ArgumentException("Missing resource definition.");
            }
        }
    }
}
