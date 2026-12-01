using System;
namespace DoomInc.Prototype
{
    // Versioned xorshift32. Birth and ambient movement own separate instances.
    public sealed class PrototypeRandomState
    {
        public const int AlgorithmVersion = 1;
        public uint State { get; private set; }
        public PrototypeRandomState(uint state) { if (state == 0) throw new ArgumentException("Zero random state."); State = state; }
        public double NextUnit()
        { uint x = State; x ^= x << 13; x ^= x >> 17; x ^= x << 5; State = x; return x / 4294967296.0; }
        internal void Commit(uint state) { if (state == 0) throw new ArgumentException(); State = state; }
    }
}
