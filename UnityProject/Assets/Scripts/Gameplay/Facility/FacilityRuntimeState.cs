using System;

namespace DoomInc.Prototype
{
    public sealed class FacilityRuntimeState
    {
        public FacilityBalanceDefinition Definition { get; }
        public int CurrentDurability { get; private set; }
        public long Id { get; internal set; }
        public FacilityRuntimeState(FacilityBalanceDefinition definition, long id, int durability) : this(definition)
        { if (id <= 0 || durability < 0 || durability > definition.MaximumDurability) throw new ArgumentOutOfRangeException(); Id = id; CurrentDurability = durability; }

        public FacilityRuntimeState(FacilityBalanceDefinition definition)
        {
            if (definition == null) throw new ArgumentNullException(nameof(definition));
            definition.Validate();
            Definition = definition;
            CurrentDurability = definition.MaximumDurability;
        }

        public void ApplyDamage(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            CurrentDurability = amount >= CurrentDurability ? 0 : CurrentDurability - amount;
        }
    }
}
