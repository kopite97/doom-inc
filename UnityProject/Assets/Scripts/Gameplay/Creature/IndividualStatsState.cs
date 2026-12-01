using System;
namespace DoomInc.Prototype
{
    public sealed class IndividualStatsState
    {
        public BaseStatValues BirthValues { get; }
        public string TraitId { get; }
        public float MovementSpeed { get; }
        public IndividualStatsState(BaseStatValues values, TraitDefinition trait = null)
        {
            values.Validate(); trait?.Validate(); BirthValues = values;
            TraitId = trait == null ? "" : trait.DefinitionId;
            MovementSpeed = values.movementSpeed * (trait == null ? 1 : trait.SpeedMultiplier);
            if (!(MovementSpeed > 0) || float.IsInfinity(MovementSpeed)) throw new ArgumentException("Invalid effective speed.");
        }
    }
}
