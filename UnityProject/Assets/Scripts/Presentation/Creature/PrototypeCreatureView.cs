using System;
using UnityEngine;

namespace DoomInc.Prototype
{
    public sealed class PrototypeCreatureView : MonoBehaviour
    {
        [SerializeField] private CreatureBalanceDefinition definition;
        [SerializeField] private SpriteFramePlayer framePlayer;
        [SerializeField] private Transform speechBubbleAnchor;
        public CreatureBalanceDefinition Definition => definition;
        public CreatureRuntimeState State { get; private set; }
        public SpriteFramePlayer FramePlayer => framePlayer;
        public Transform SpeechBubbleAnchor => speechBubbleAnchor;

        public void ValidateBindings()
        {
            if (definition == null || framePlayer == null || speechBubbleAnchor == null)
                throw new InvalidOperationException($"Missing creature prefab reference: {name}.");
            definition.Validate();
            framePlayer.ValidateBindings();
        }

        public void Bind(CreatureRuntimeState state)
        {
            ValidateBindings();
            if (state == null || state.Definition != definition)
                throw new ArgumentException("State must reference this prefab's definition.", nameof(state));
            State = state;
        }

        public void Unbind() => State = null;
        public void Present(Vector2 position, float seconds)
        {
            transform.position = position;
            if (isActiveAndEnabled) framePlayer.Advance(seconds);
        }
    }
}
