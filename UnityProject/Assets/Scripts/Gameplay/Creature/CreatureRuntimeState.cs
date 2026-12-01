using System;

namespace DoomInc.Prototype
{
    // The caller owns the individual state. This is not a birth or restore command.
    public sealed class CreatureRuntimeState
    {
        public CreatureBalanceDefinition Definition { get; }
        public HealthState Health { get; }
        public IndividualStatsState Stats { get; }
        public int CurrentHealth => Health.Current;
        public long Id { get; internal set; }
        public MovementState Movement { get; } = new MovementState();
        public CreatureRuntimeState(CreatureBalanceDefinition definition, long id, int health) : this(definition)
        { if (id <= 0) throw new ArgumentOutOfRangeException(); Id = id; Health = new HealthState(Stats.BirthValues.maximumHealth, health); }
        public CreatureRuntimeState(CreatureBalanceDefinition definition, long id, IndividualStatsState stats, int health)
        { if (definition == null || stats == null || id <= 0) throw new ArgumentException(); definition.Validate(); Definition = definition; Id = id; Stats = stats; Health = new HealthState(stats.BirthValues.maximumHealth, health); }

        public CreatureRuntimeState(CreatureBalanceDefinition definition)
        {
            if (definition == null) throw new ArgumentNullException(nameof(definition));
            definition.Validate();
            Definition = definition;
            Stats = new IndividualStatsState(new BaseStatValues(definition.MaximumHealth, definition.MovementSpeed));
            Health = new HealthState(definition.MaximumHealth, definition.MaximumHealth);
        }

        public void ApplyDamage(int amount)
        {
            Health.ApplyDamage(amount);
        }
    }
}
