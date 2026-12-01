using System;
using UnityEngine;
namespace DoomInc.Prototype
{
    [CreateAssetMenu(menuName = "Doom Inc/Portable Cultivation")]
    public sealed class PortableCultivationDefinition : ScriptableObject
    {
        [SerializeField] private string definitionId = "first-portable-cultivation";
        [SerializeField] private CharacterBalanceDefinition protagonist, assistant;
        [SerializeField] private CreatureBalanceDefinition creature;
        [SerializeField] private PrototypeResourceDefinition biomass, wood, stone;
        [SerializeField] private DialogueDefinition meeting, guide;
        [SerializeField] private int materialCost = 10, holdingLimit = 5, initialWood = 20, initialStone = 10;
        [SerializeField] private float workRequired = 20;
        public string DefinitionId => definitionId;
        public CharacterBalanceDefinition Protagonist => protagonist;
        public CharacterBalanceDefinition Assistant => assistant;
        public CreatureBalanceDefinition Creature => creature;
        public PrototypeResourceDefinition Biomass => biomass;
        public PrototypeResourceDefinition Wood => wood;
        public PrototypeResourceDefinition Stone => stone;
        public DialogueDefinition Meeting => meeting;
        public DialogueDefinition Guide => guide;
        public int MaterialCost => materialCost;
        public int HoldingLimit => holdingLimit;
        public int InitialWood => initialWood;
        public int InitialStone => initialStone;
        public float WorkRequired => workRequired;
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(definitionId) || protagonist == null || assistant == null || creature == null || biomass == null || wood == null || stone == null || meeting == null || guide == null) throw new ArgumentException("Incomplete cultivation definition.");
            protagonist.Validate(); assistant.Validate(); creature.Validate(); biomass.Validate(); wood.Validate(); stone.Validate(); meeting.Validate(); guide.Validate();
            if (protagonist.Role != CharacterRole.Protagonist || assistant.Role != CharacterRole.Assistant || materialCost < 1 || holdingLimit < creature.HoldingCost || initialWood < 0 || initialStone < 0 || !(workRequired > 0) || float.IsInfinity(workRequired)) throw new ArgumentException("Invalid cultivation values.");
            if (protagonist.DefinitionId == assistant.DefinitionId || biomass.DefinitionId == wood.DefinitionId || biomass.DefinitionId == stone.DefinitionId || wood.DefinitionId == stone.DefinitionId || meeting.DefinitionId == guide.DefinitionId) throw new ArgumentException("Duplicate cultivation definition ID.");
        }
    }
}
