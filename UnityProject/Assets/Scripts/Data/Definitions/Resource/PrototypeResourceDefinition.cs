using System;
using UnityEngine;
namespace DoomInc.Prototype
{
    [CreateAssetMenu(menuName = "Doom Inc/Prototype Resource")]
    public sealed class PrototypeResourceDefinition : ScriptableObject
    {
        [SerializeField] private string definitionId;
        [SerializeField] private string displayNameKey;
        public string DefinitionId => definitionId;
        public string DisplayNameKey => displayNameKey;
        public void Validate() { if (string.IsNullOrWhiteSpace(definitionId) || string.IsNullOrWhiteSpace(displayNameKey)) throw new ArgumentException("Invalid resource."); }
    }
}
