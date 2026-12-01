using System;
using UnityEngine;
namespace DoomInc.Prototype
{
    [CreateAssetMenu(menuName = "Doom Inc/Natural Object")]
    public sealed class NaturalObjectDefinition : ScriptableObject
    {
        [SerializeField] private string definitionId;
        [SerializeField] private bool blocksMovement = true;
        [SerializeField] private Sprite sprite;
        public string DefinitionId => definitionId;
        public bool BlocksMovement => blocksMovement;
        public Sprite Sprite => sprite;
        [SerializeField] private PrototypeResourceDefinition resource;
        [SerializeField, Min(0)] private int initialQuantity;
        public PrototypeResourceDefinition Resource => resource;
        public int InitialQuantity => initialQuantity;
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(definitionId)) throw new InvalidOperationException("Natural definition ID required.");
            if (initialQuantity < 0 || (resource == null && initialQuantity != 0)) throw new InvalidOperationException("Invalid natural resource quantity.");
            if (resource != null) resource.Validate();
        }
    }
}
