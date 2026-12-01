namespace DoomInc.Prototype
{
    public enum MovementStatus { Idle, WaitingForPath, Searching, Moving, Arrived, Unreachable, Cancelled }
    public sealed class MovementState
    {
        public MovementStatus Status { get; internal set; }
        public MapCell Goal { get; internal set; }
        public long TargetId { get; internal set; }
        public bool HasGoal { get; internal set; }
        public long Sequence { get; internal set; }
        public GridPath Path { get; internal set; }
        public int PathIndex { get; internal set; }
        public long PathVersion { get; internal set; }
        public MapCell SegmentFrom { get; internal set; }
        public MapCell SegmentTo { get; internal set; }
        public double SegmentElapsed { get; internal set; }
        public double SegmentDuration { get; internal set; }
        public bool InSegment { get; internal set; }
    }
}
