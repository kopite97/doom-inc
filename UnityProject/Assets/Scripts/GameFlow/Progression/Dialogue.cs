using System;
namespace DoomInc.Prototype
{
    public sealed class Dialogue
    {
        private readonly PrototypeSession session;
        public Dialogue(PrototypeSession session) { this.session = session; }
        public DialogueDefinition Current
        {
            get
            {
                var c = session.Catalog.Cultivation; var p = session.Progress;
                if (c == null || p == null || p.DialogueId.Length == 0) return null;
                if (p.DialogueId == c.Meeting.DefinitionId) return c.Meeting;
                if (p.DialogueId == c.Guide.DefinitionId) return c.Guide;
                throw new InvalidOperationException("Unknown dialogue.");
            }
        }
        public void Next()
        {
            if (session.Disposed || session.Loading || Current == null) return;
            var p = session.Progress;
            if (++p.DialogueLine < Current.Lines.Count) return;
            if (Current == session.Catalog.Cultivation.Meeting) p.MeetingComplete = true; else p.GuideComplete = true;
            p.DialogueLine = 0; p.DialogueId = "";
            if (p.TutorialEnabled && !p.GuideComplete) p.DialogueId = session.Catalog.Cultivation.Guide.DefinitionId;
        }
        public void SetTutorial(bool enabled)
        {
            if (session.Disposed || session.Progress == null) return;
            var p = session.Progress; p.TutorialEnabled = enabled;
            if (!enabled && Current == session.Catalog.Cultivation.Guide) { p.DialogueId = ""; p.DialogueLine = 0; }
            if (enabled && p.MeetingComplete && !p.GuideComplete && !p.FirstBirthComplete && session.Cycle == null && p.DialogueId.Length == 0) p.DialogueId = session.Catalog.Cultivation.Guide.DefinitionId;
        }
        public void DismissBirth() { if (!session.Disposed && session.Progress != null) session.Progress.BirthNotificationVisible = false; }
    }
}
