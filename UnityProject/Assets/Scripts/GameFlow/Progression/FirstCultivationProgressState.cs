namespace DoomInc.Prototype
{
    public sealed class FirstCultivationProgressState
    {
        public bool MeetingComplete { get; internal set; }
        public bool GuideComplete { get; internal set; }
        public bool FirstBirthComplete { get; internal set; }
        public bool BirthNotificationVisible { get; internal set; }
        public bool TutorialEnabled { get; internal set; }
        public string DialogueId { get; internal set; } = "";
        public int DialogueLine { get; internal set; }
        public bool HighlightAssistant => TutorialEnabled && MeetingComplete && GuideComplete && !FirstBirthComplete;
    }
}
