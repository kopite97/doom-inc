using System;
using UnityEngine;
namespace DoomInc.Prototype
{
    public enum CharacterRole { Protagonist, Assistant }
    [CreateAssetMenu(menuName = "Doom Inc/Character Balance")]
    public sealed class CharacterBalanceDefinition : ScriptableObject
    {
        [SerializeField] private string definitionId;
        [SerializeField] private CharacterRole role;
        [SerializeField] private BaseStatValues baseStats = new BaseStatValues(100, 2);
        [SerializeField] private float harvestRate = 1, cultivationRate = 1;
        public string DefinitionId => definitionId;
        public CharacterRole Role => role;
        public BaseStatValues BaseStats => baseStats;
        public float HarvestRate => harvestRate;
        public float CultivationRate => cultivationRate;
        public void Validate()
        {
            baseStats.Validate();
            if (string.IsNullOrWhiteSpace(definitionId) || !Enum.IsDefined(typeof(CharacterRole), role) || !(harvestRate > 0) || !(cultivationRate > 0) || float.IsInfinity(harvestRate) || float.IsInfinity(cultivationRate)) throw new ArgumentException("Invalid character definition.");
        }
    }
}
