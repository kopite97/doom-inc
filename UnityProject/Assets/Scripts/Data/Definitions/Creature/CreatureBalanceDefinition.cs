using System;
using UnityEngine;

namespace DoomInc.Prototype
{
    [CreateAssetMenu(menuName = "Doom Inc/Creature Balance")]
    public sealed class CreatureBalanceDefinition : ScriptableObject
    {
        [SerializeField] private string definitionId;
        [SerializeField, Min(1), Tooltip("Development sample, not final balance.")] private int holdingCost;
        [SerializeField, Min(1), Tooltip("Development sample, not final balance.")] private int maximumHealth;
        public string DefinitionId => definitionId;
        public int HoldingCost => holdingCost;
        public int MaximumHealth => maximumHealth;
        [SerializeField, Min(.01f), Tooltip("Prototype cells per second; development value.")] private float movementSpeed = 2f;
        public float MovementSpeed => movementSpeed;
        [SerializeField] private StatGenerationRange generationRange = new StatGenerationRange { minimumHealth = 90, maximumHealth = 110, minimumSpeed = 1.8f, maximumSpeed = 2.2f };
        [SerializeField] private TraitDefinition birthTrait;
        [SerializeField, Range(0, 1)] private float traitProbability;
        public StatGenerationRange GenerationRange => generationRange;
        public TraitDefinition BirthTrait => birthTrait;
        public float TraitProbability => traitProbability;

        public void Validate()
        {
            generationRange.Validate(); birthTrait?.Validate();
            if (float.IsNaN(traitProbability) || traitProbability < 0 || traitProbability > 1 || (traitProbability > 0 && birthTrait == null)) throw new InvalidOperationException("Invalid trait probability.");
            if (string.IsNullOrWhiteSpace(definitionId) || holdingCost <= 0 || maximumHealth <= 0 || movementSpeed <= 0 || float.IsNaN(movementSpeed) || float.IsInfinity(movementSpeed))
                throw new InvalidOperationException($"Invalid creature balance: {name}.");
        }
    }
}
