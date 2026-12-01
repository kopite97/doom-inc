using System;
using UnityEngine;
namespace DoomInc.Prototype
{
    [CreateAssetMenu(menuName = "Doom Inc/Trait")]
    public sealed class TraitDefinition : ScriptableObject
    {
        [SerializeField] private string definitionId;
        [SerializeField] private string displayNameKey;
        [SerializeField] private float speedMultiplier = 1.1f;
        public string DefinitionId => definitionId;
        public string DisplayNameKey => displayNameKey;
        public float SpeedMultiplier => speedMultiplier;
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(definitionId) || string.IsNullOrWhiteSpace(displayNameKey) || speedMultiplier <= 0 || float.IsNaN(speedMultiplier) || float.IsInfinity(speedMultiplier)) throw new ArgumentException("Invalid trait.");
        }
    }
}
