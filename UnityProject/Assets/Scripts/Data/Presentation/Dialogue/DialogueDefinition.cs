using System;
using UnityEngine;
namespace DoomInc.Prototype
{
    [Serializable]
    public struct DialogueLine { public string textKey; public CharacterRole speaker; }
    [CreateAssetMenu(menuName = "Doom Inc/Dialogue")]
    public sealed class DialogueDefinition : ScriptableObject
    {
        [SerializeField] private string definitionId;
        [SerializeField] private CharacterRole leftRole = CharacterRole.Assistant, rightRole = CharacterRole.Protagonist;
        [SerializeField] private Sprite leftPortrait, rightPortrait;
        [SerializeField] private DialogueLine[] lines = Array.Empty<DialogueLine>();
        public string DefinitionId => definitionId;
        public CharacterRole LeftRole => leftRole;
        public CharacterRole RightRole => rightRole;
        public Sprite LeftPortrait => leftPortrait;
        public Sprite RightPortrait => rightPortrait;
        public System.Collections.Generic.IReadOnlyList<DialogueLine> Lines => lines;
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(definitionId) || lines == null || lines.Length == 0 || leftRole == rightRole) throw new ArgumentException("Invalid dialogue.");
            foreach (var line in lines) if (string.IsNullOrWhiteSpace(line.textKey) || !Enum.IsDefined(typeof(CharacterRole), line.speaker)) throw new ArgumentException("Invalid dialogue line.");
        }
    }
}
