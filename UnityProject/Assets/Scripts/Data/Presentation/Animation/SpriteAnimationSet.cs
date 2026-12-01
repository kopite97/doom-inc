using System;
using UnityEngine;

namespace DoomInc.Prototype
{
    public enum SpriteMotion { Idle, Work }

    [CreateAssetMenu(menuName = "Doom Inc/Sprite Animation Set")]
    public sealed class SpriteAnimationSet : ScriptableObject
    {
        [SerializeField] private Sprite[] idleFrames;
        [SerializeField] private float idleFrameSeconds;
        [SerializeField] private Sprite[] workFrames;
        [SerializeField] private float workFrameSeconds;

        public int FrameCount(SpriteMotion motion) => Frames(motion).Length;
        public Sprite Frame(SpriteMotion motion, int index) => Frames(motion)[index];
        public float FrameSeconds(SpriteMotion motion)
        {
            switch (motion)
            {
                case SpriteMotion.Idle: return idleFrameSeconds;
                case SpriteMotion.Work: return workFrameSeconds;
                default: throw new ArgumentOutOfRangeException(nameof(motion));
            }
        }

        private Sprite[] Frames(SpriteMotion motion)
        {
            switch (motion)
            {
                case SpriteMotion.Idle: return idleFrames;
                case SpriteMotion.Work: return workFrames;
                default: throw new ArgumentOutOfRangeException(nameof(motion));
            }
        }

        public void Validate()
        {
            foreach (SpriteMotion motion in Enum.GetValues(typeof(SpriteMotion)))
            {
                var frames = Frames(motion);
                float seconds = FrameSeconds(motion);
                if (frames == null || frames.Length == 0 || !(seconds > 0) || float.IsInfinity(seconds))
                    throw new InvalidOperationException($"Missing frames or invalid timing: {name}/{motion}.");
                foreach (var sprite in frames)
                    if (sprite == null) throw new InvalidOperationException($"Missing sprite: {name}/{motion}.");
            }
        }
    }
}
