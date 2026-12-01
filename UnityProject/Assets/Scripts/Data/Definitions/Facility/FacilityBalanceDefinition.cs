using System;
using UnityEngine;

namespace DoomInc.Prototype
{
    [CreateAssetMenu(menuName = "Doom Inc/Facility Balance")]
    public sealed class FacilityBalanceDefinition : ScriptableObject
    {
        [SerializeField] private string definitionId;
        [SerializeField, Min(1), Tooltip("Development sample, not final balance.")] private int maximumDurability;
        public string DefinitionId => definitionId;
        public int MaximumDurability => maximumDurability;

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(definitionId) || maximumDurability <= 0)
                throw new InvalidOperationException($"Invalid facility balance: {name}.");
        }
    }
}
