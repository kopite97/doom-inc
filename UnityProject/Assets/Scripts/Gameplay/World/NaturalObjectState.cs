namespace DoomInc.Prototype
{
    public sealed class NaturalObjectState
    {
        public long Id { get; }
        public NaturalObjectDefinition Definition { get; }
        public int Remaining { get; internal set; }
        public NaturalObjectState(long id, NaturalObjectDefinition definition) { Id = id; Definition = definition; Remaining = definition.InitialQuantity; }
    }
}
