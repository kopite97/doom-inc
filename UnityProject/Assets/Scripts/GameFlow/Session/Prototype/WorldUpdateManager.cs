using System;
namespace DoomInc.Prototype
{
    public sealed class WorldUpdateManager
    {
        private readonly PrototypeSession session;
        public long TickCount { get; private set; }
        public WorldUpdateManager(PrototypeSession session) { this.session = session; }
        public void Tick(double realSeconds, Action captureBoundary = null, Action<float> present = null)
        {
            if (realSeconds < 0 || double.IsNaN(realSeconds) || double.IsInfinity(realSeconds)) throw new ArgumentOutOfRangeException(nameof(realSeconds));
            if (session.Disposed) return;
            TickCount++;
            bool running = !session.SimulationPaused;
            if (running) { session.Paths.Tick(realSeconds); session.Characters.Tick(realSeconds); session.Creatures.Tick(realSeconds); session.GameSeconds += realSeconds; }
            captureBoundary?.Invoke();
            if (!session.Disposed) present?.Invoke(running ? (float)realSeconds : 0);
        }
    }
}
