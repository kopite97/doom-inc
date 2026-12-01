namespace DoomInc.Prototype
{
    public sealed class PrototypeStartRequest
    {
        public BaseStatValues AssistantStats { get; }
        public float HarvestRate { get; }
        public float CultivationRate { get; }
        public bool TutorialEnabled { get; }
        public uint BirthSeed { get; }
        public PrototypeStartRequest(BaseStatValues assistantStats, float harvestRate, float cultivationRate, bool tutorial, uint seed)
        { AssistantStats = assistantStats; HarvestRate = harvestRate; CultivationRate = cultivationRate; TutorialEnabled = tutorial; BirthSeed = seed; }
        public static PrototypeStartRequest FromDefinition(PortableCultivationDefinition d, bool tutorial, uint seed) => new PrototypeStartRequest(d.Assistant.BaseStats, d.Assistant.HarvestRate, d.Assistant.CultivationRate, tutorial, seed);
    }
}
