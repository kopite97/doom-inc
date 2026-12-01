using System;
using UnityEngine;
namespace DoomInc.Prototype
{
    [Serializable] public struct NaturalPlacement { public string definitionId; public int x, y; }
    [CreateAssetMenu(menuName = "Doom Inc/Prototype Map")]
    public sealed class PrototypeMapDefinition : ScriptableObject
    {
        [SerializeField] private string definitionId = "forest-plain";
        [SerializeField] private int width = 250, height = 250;
        [SerializeField] private NaturalPlacement[] placements = Array.Empty<NaturalPlacement>();
        [SerializeField] private RectInt clearing = new RectInt(117, 119, 17, 13);
        public string DefinitionId => definitionId;
        public int Width => width;
        public int Height => height;
        public RectInt Clearing => clearing;
        public System.Collections.Generic.IReadOnlyList<NaturalPlacement> Placements => placements;
        public void Validate()
        { if (string.IsNullOrWhiteSpace(definitionId) || width < 1 || height < 1 || (long)width * height > 1000000 || placements == null) throw new InvalidOperationException("Invalid map definition."); }
    }
}
