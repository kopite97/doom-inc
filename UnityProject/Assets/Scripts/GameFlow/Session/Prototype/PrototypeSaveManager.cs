using System;
namespace DoomInc.Prototype
{
    public sealed class PrototypeSaveManager
    {
        private readonly PrototypeSessionManager sessions;
        private readonly PrototypeSaveStore store;
        private PrototypeSession observed;
        private double retrySeconds;
        public double SinceSuccess { get; private set; }
        public string LastError { get; private set; }
        public long SuccessCount { get; private set; }
        public PrototypeSaveManager(PrototypeSessionManager sessions, PrototypeSaveStore store) { this.sessions = sessions; this.store = store; }
        private void Observe()
        { if (ReferenceEquals(observed, sessions.Current)) return; observed = sessions.Current; SinceSuccess = 0; retrySeconds = 0; LastError = null; }
        public void Tick(double seconds)
        {
            Observe(); if (seconds < 0 || double.IsNaN(seconds) || double.IsInfinity(seconds)) throw new ArgumentOutOfRangeException(nameof(seconds));
            if (observed == null || observed.Disposed || observed.SimulationPaused) return;
            SinceSuccess += seconds; retrySeconds = Math.Max(0, retrySeconds - seconds);
            if (SinceSuccess >= 300 && retrySeconds <= 0 && !Save()) retrySeconds = 5;
        }
        public bool Save()
        {
            Observe(); var source = observed; if (source == null || source.Disposed || source.Loading) { LastError = "Session unavailable."; return false; }
            long generation = source.Generation;
            try
            {
                var snapshot = PrototypeSessionSnapshot.Capture(source); store.Save(snapshot);
                if (!ReferenceEquals(sessions.Current, source) || sessions.Generation != generation || source.Disposed) return false;
                source.CommitSequence = snapshot.commitSequence; SinceSuccess = 0; retrySeconds = 0; LastError = null; SuccessCount++; return true;
            }
            catch (Exception error) { if (ReferenceEquals(sessions.Current, source) && sessions.Generation == generation) LastError = error.Message; return false; }
        }
        public bool SaveBeforeTransition() => Save();
    }
}
