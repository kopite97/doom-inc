namespace DoomInc.Prototype
{
    public enum AssistantActivity { Idle, FindingMaterial, Moving, Harvesting, Cultivating, WaitingForBirth, Complete }
    public enum CultivationWaitReason { None, NoMaterial, NoPath, NoBirthCell, Unavailable }
    public sealed class AssistantWorkState
    {
        public long CycleId { get; internal set; }
        public long SourceId { get; internal set; }
        public AssistantActivity Activity { get; internal set; }
        public CultivationWaitReason WaitReason { get; internal set; }
        public double HarvestProgress { get; internal set; }
        internal double RetrySeconds;
    }
}
