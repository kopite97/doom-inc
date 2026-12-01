using System;
namespace DoomInc.Prototype
{
    public static class MovementStepper
    {
        public static double Duration(MapCell from, MapCell to, float speed)
        { if (speed <= 0) throw new ArgumentOutOfRangeException(nameof(speed)); return (from.X != to.X && from.Y != to.Y ? Math.Sqrt(2) : 1) / speed; }
        public static double Advance(MovementState state, double seconds)
        {
            double used = Math.Min(seconds, Math.Max(0, state.SegmentDuration - state.SegmentElapsed));
            state.SegmentElapsed += used; return seconds - used;
        }
    }
}
