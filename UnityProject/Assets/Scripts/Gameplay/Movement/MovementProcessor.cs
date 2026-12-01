using System;
using UnityEngine;
namespace DoomInc.Prototype
{
    // Stateless with respect to entity lifetime: owners hold all state and active sets.
    public sealed class MovementProcessor
    {
        private readonly MapSpatialState map;
        private readonly MapSpatialCommands commands;
        private readonly PathRequestManager paths;
        public MovementProcessor(MapSpatialState map, MapSpatialCommands commands, PathRequestManager paths)
        { this.map = map; this.commands = commands; this.paths = paths; }
        public void Request(long id, MovementState m, MapCell goal, long target = 0)
        {
            if (map.Find(id) == null || !map.Contains(goal) || (target != 0 && map.Find(target) == null)) throw new ArgumentException("Invalid movement target.");
            Cancel(id, m); m.Goal = goal; m.TargetId = target; m.HasGoal = true; Submit(id, m, true);
        }
        public void Restore(long id, MovementState m, MovementStatus status, bool hasGoal, MapCell goal, long target)
        {
            if (!Enum.IsDefined(typeof(MovementStatus), status)) throw new ArgumentException("Invalid movement state.");
            if (hasGoal)
            {
                if (status == MovementStatus.Idle || status == MovementStatus.Cancelled || status == MovementStatus.Arrived) throw new ArgumentException("Unexpected movement goal.");
                Request(id, m, goal, target);
            }
            else
            {
                if (target != 0 || status == MovementStatus.Moving || status == MovementStatus.Searching || status == MovementStatus.WaitingForPath || status == MovementStatus.Unreachable) throw new ArgumentException("Missing movement goal.");
                m.Status = status;
            }
        }
        public void Cancel(long id, MovementState m)
        { paths.Cancel(id); m.Sequence++; m.HasGoal = false; m.TargetId = 0; m.Path = null; m.InSegment = false; m.Status = MovementStatus.Cancelled; }
        private void Submit(long id, MovementState m, bool urgent)
        { m.Sequence++; m.Path = null; m.InSegment = false; m.PathVersion = map.TraversalVersion; paths.Submit(id, m.Sequence, map.Find(id).Cell, m.Goal, urgent); m.Status = MovementStatus.WaitingForPath; }
        public Vector2 Display(long id, MovementState m) => m.InSegment ? Vector2.Lerp(m.SegmentFrom.Center, m.SegmentTo.Center, (float)(m.SegmentElapsed / m.SegmentDuration)) : map.Find(id).Cell.Center;
        public bool Protects(long id, MovementState m, RectInt area)
        {
            var cell = map.Find(id).Cell;
            if (area.Contains(new Vector2Int(cell.X, cell.Y))) return true;
            return m.InSegment && (area.Contains(new Vector2Int(m.SegmentTo.X, m.SegmentTo.Y)) || (m.SegmentFrom.X != m.SegmentTo.X && m.SegmentFrom.Y != m.SegmentTo.Y && (area.Contains(new Vector2Int(m.SegmentFrom.X, m.SegmentTo.Y)) || area.Contains(new Vector2Int(m.SegmentTo.X, m.SegmentFrom.Y)))));
        }
        public void Advance(long id, MovementState m, float speed, double seconds)
        {
            if (!m.HasGoal) return;
                if (m.TargetId != 0 && map.Find(m.TargetId) == null) { Cancel(id, m); return; }
                if (m.Status == MovementStatus.Unreachable) { if (m.PathVersion != map.TraversalVersion) Submit(id, m, false); else return; }
                var result = paths.TakeCompleted(id);
                if (result != null)
                {
                    if (result.SessionGeneration != paths.SessionGeneration || result.Sequence != m.Sequence || result.Version != map.TraversalVersion || result.Start != map.Find(id).Cell || result.Goal != m.Goal || result.Status == SearchStatus.Stale) { Submit(id, m, false); return; }
                    m.PathVersion = result.Version;
                    if (result.Status == SearchStatus.Unreachable) { m.Status = MovementStatus.Unreachable; return; }
                    m.Path = result.Path; m.PathIndex = 1; m.Status = MovementStatus.Moving;
                }
                else if (paths.Find(id) != null) { m.Status = paths.Find(id).Ready ? MovementStatus.Searching : MovementStatus.WaitingForPath; return; }
                if (m.Path == null) return;
                double remaining = seconds;
                while (remaining > 0 && m.Path != null)
                {
                    if (!m.InSegment)
                    {
                        if (m.PathVersion != map.TraversalVersion) { Submit(id, m, false); break; }
                        if (m.PathIndex >= m.Path.Count) { m.Status = MovementStatus.Arrived; m.HasGoal = false; m.TargetId = 0; m.Path = null;  break; }
                        var from = map.Find(id).Cell; var to = m.Path[m.PathIndex];
                        if (!map.CanStep(from, to)) { Submit(id, m, true); break; }
                        m.SegmentFrom = from; m.SegmentTo = to; m.SegmentDuration = MovementStepper.Duration(from, to, speed); m.SegmentElapsed = 0; m.InSegment = true;
                    }
                    remaining = MovementStepper.Advance(m, remaining);
                    if (m.SegmentElapsed + 1e-10 < m.SegmentDuration) break;
                    if (!map.CanStep(m.SegmentFrom, m.SegmentTo)) { m.InSegment = false; Submit(id, m, true); break; }
                    commands.Move(id, m.SegmentTo); m.InSegment = false; m.PathIndex++;
                    if (m.PathIndex >= m.Path.Count) { m.Status = MovementStatus.Arrived; m.HasGoal = false; m.TargetId = 0; m.Path = null;  }
                }
        }
    }
}
