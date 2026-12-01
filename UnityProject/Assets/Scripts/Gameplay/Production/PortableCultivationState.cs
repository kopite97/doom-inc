namespace DoomInc.Prototype
{
    public enum PortableCultivationPhase { Collecting, Cultivating, Complete }
    public sealed class PortableCultivationState
    {
        public long Id { get; internal set; }
        public long AssistantId { get; internal set; }
        public long ItemId { get; internal set; }
        public int ReservedCost { get; internal set; }
        public bool Consumed { get; internal set; }
        public double Progress { get; internal set; }
        public long BornId { get; internal set; }
        public PortableCultivationPhase Phase { get; internal set; }
    }
}
