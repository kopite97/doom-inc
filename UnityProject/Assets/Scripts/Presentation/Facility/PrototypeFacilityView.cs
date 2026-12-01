using System;
using UnityEngine;

namespace DoomInc.Prototype
{
    public sealed class PrototypeFacilityView : MonoBehaviour
    {
        [SerializeField] private FacilityBalanceDefinition definition;
        [SerializeField] private SpriteFramePlayer framePlayer;
        public FacilityBalanceDefinition Definition => definition;
        public FacilityRuntimeState State { get; private set; }
        public SpriteFramePlayer FramePlayer => framePlayer;

        public void ValidateBindings()
        {
            if (definition == null || framePlayer == null)
                throw new InvalidOperationException($"Missing facility prefab reference: {name}.");
            definition.Validate();
            framePlayer.ValidateBindings();
        }

        public void Bind(FacilityRuntimeState state)
        {
            ValidateBindings();
            if (state == null || state.Definition != definition)
                throw new ArgumentException("State must reference this prefab's definition.", nameof(state));
            State = state;
        }

        public void Unbind() => State = null;
    }
}
