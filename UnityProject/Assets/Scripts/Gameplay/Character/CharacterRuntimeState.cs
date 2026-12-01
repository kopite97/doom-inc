using System;
namespace DoomInc.Prototype
{
    public sealed class CharacterRuntimeState
    {
        public long Id { get; }
        public CharacterBalanceDefinition Definition { get; }
        public IndividualStatsState Stats { get; }
        public HealthState Health { get; }
        public MovementState Movement { get; } = new MovementState();
        public AssistantWorkState Work { get; }
        public float HarvestRate { get; }
        public float CultivationRate { get; }
        public CharacterRuntimeState(long id, CharacterBalanceDefinition definition, BaseStatValues values, int health, float harvestRate, float cultivationRate)
        {
            if (id <= 0 || definition == null || !(harvestRate > 0) || !(cultivationRate > 0) || float.IsInfinity(harvestRate) || float.IsInfinity(cultivationRate)) throw new ArgumentException("Invalid character.");
            definition.Validate(); Id = id; Definition = definition; Stats = new IndividualStatsState(values);
            Health = new HealthState(values.maximumHealth, health); HarvestRate = harvestRate; CultivationRate = cultivationRate;
            if (definition.Role == CharacterRole.Assistant) Work = new AssistantWorkState();
        }
    }
}
