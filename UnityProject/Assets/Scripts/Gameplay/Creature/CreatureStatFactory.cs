using System;
namespace DoomInc.Prototype
{
    public static class CreatureStatFactory
    {
        public static IndividualStatsState Generate(CreatureBalanceDefinition definition, Func<double> nextUnit)
        {
            definition.Validate(); var range = definition.GenerationRange;
            double hp = Checked(nextUnit()), speed = Checked(nextUnit()), trait = Checked(nextUnit());
            var values = new BaseStatValues(range.minimumHealth + (int)(hp * ((long)range.maximumHealth - range.minimumHealth + 1)), (float)(range.minimumSpeed + speed * (range.maximumSpeed - range.minimumSpeed)));
            return new IndividualStatsState(values, trait < definition.TraitProbability ? definition.BirthTrait : null);
        }
        private static double Checked(double value)
        { if (double.IsNaN(value) || value < 0 || value >= 1) throw new ArgumentOutOfRangeException(nameof(value)); return value; }
        public static IndividualStatsState Restore(CreatureBalanceDefinition definition, BaseStatValues values, string traitId)
        {
            definition.Validate(); values.Validate();
            if (!definition.GenerationRange.Contains(values)) throw new ArgumentException("Birth stats outside definition range.");
            if (traitId == null || (traitId.Length > 0 && (definition.BirthTrait == null || definition.BirthTrait.DefinitionId != traitId || definition.TraitProbability <= 0))) throw new ArgumentException("Unknown trait.");
            return new IndividualStatsState(values, traitId.Length == 0 ? null : definition.BirthTrait);
        }
    }
}
