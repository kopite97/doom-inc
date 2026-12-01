using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
namespace DoomInc.Prototype
{
    public static class PrototypeContentSignature
    {
        public static string Hash(string value)
        { using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(value))).Replace("-", "").ToLowerInvariant(); }
        private static object CultivationValues(PortableCultivationDefinition d)
        {
            if (d == null) return null;
            return new { id = d.DefinitionId, creature = d.Creature.DefinitionId, cost = d.MaterialCost, work = d.WorkRequired, limit = d.HoldingLimit, wood = d.InitialWood, stone = d.InitialStone,
                resources = new[] { d.Biomass.DefinitionId, d.Wood.DefinitionId, d.Stone.DefinitionId },
                characters = new[] { d.Protagonist, d.Assistant }.Select(c => new { id = c.DefinitionId, role = c.Role, stats = c.BaseStats, harvest = c.HarvestRate, cultivation = c.CultivationRate }),
                dialogues = new[] { d.Meeting, d.Guide }.Select(c => new { id = c.DefinitionId, count = c.Lines.Count }) };
        }
        public static string Compute(PrototypeDefinitionCatalog catalog)
        {
            return Hash(JsonConvert.SerializeObject(new {
                map = new { id = catalog.Map.DefinitionId, width = catalog.Map.Width, height = catalog.Map.Height, clearing = new { x = catalog.Map.Clearing.x, y = catalog.Map.Clearing.y, width = catalog.Map.Clearing.width, height = catalog.Map.Clearing.height }, placements = catalog.Map.Placements },
                creatures = catalog.Creatures.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => new { id = p.Key, health = p.Value.MaximumHealth, cost = p.Value.HoldingCost, speed = p.Value.MovementSpeed, range = p.Value.GenerationRange, probability = p.Value.TraitProbability, trait = p.Value.BirthTrait == null ? null : new { id = p.Value.BirthTrait.DefinitionId, multiplier = p.Value.BirthTrait.SpeedMultiplier } }),
                facilities = catalog.Facilities.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => new { id = p.Key, durability = p.Value.MaximumDurability }),
                naturals = catalog.Naturals.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => new { id = p.Key, blocks = p.Value.BlocksMovement, resource = p.Value.Resource == null ? "" : p.Value.Resource.DefinitionId, quantity = p.Value.InitialQuantity }),
                cultivation = CultivationValues(catalog.Cultivation)
            }, Formatting.None));
        }
    }
}
