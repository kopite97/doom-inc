using System;
using UnityEngine;

namespace DoomInc.Prototype
{
    public sealed class SpriteFramePlayer : MonoBehaviour
    {
        [SerializeField] private SpriteAnimationSet animationSet;
        [SerializeField] private SpriteRenderer targetRenderer;
        private double elapsed;
        public SpriteMotion Motion { get; private set; }
        public int FrameIndex { get; private set; }
        public bool Paused { get; private set; }
        public SpriteAnimationSet AnimationSet => animationSet;
        public SpriteRenderer TargetRenderer => targetRenderer;

        public void ValidateBindings()
        {
            if (animationSet == null || targetRenderer == null)
                throw new InvalidOperationException($"Missing animation or renderer: {name}.");
            animationSet.Validate();
        }

        private void OnEnable()
        {
            ValidateBindings();
            Play(SpriteMotion.Idle);
        }

        private void OnDisable() { elapsed = 0; FrameIndex = 0; Paused = true; }

        public void Play(SpriteMotion motion)
        {
            ValidateBindings();
            animationSet.FrameCount(motion); // Reject an invalid motion before changing state.
            Motion = motion;
            elapsed = 0;
            FrameIndex = 0;
            Paused = false;
            targetRenderer.sprite = animationSet.Frame(Motion, FrameIndex);
        }

        public void SetPaused(bool paused) => Paused = paused;

        public void Advance(float seconds)
        {
            if (seconds < 0 || float.IsNaN(seconds) || float.IsInfinity(seconds))
                throw new ArgumentOutOfRangeException(nameof(seconds));
            if (Paused) return;
            double frameTime = animationSet.FrameSeconds(Motion);
            double duration = frameTime * animationSet.FrameCount(Motion);
            elapsed = (elapsed + seconds) % duration;
            int next = (int)(elapsed / frameTime);
            if (FrameIndex == next) return;
            FrameIndex = next;
            targetRenderer.sprite = animationSet.Frame(Motion, FrameIndex);
        }
    }
}
