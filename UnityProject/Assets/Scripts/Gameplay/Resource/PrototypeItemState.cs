using System;
namespace DoomInc.Prototype
{
    public enum PrototypeItemLocation { Ground, PortableTool }
    public sealed class PrototypeItemState
    {
        public long Id { get; }
        public string ResourceId { get; }
        public int Quantity { get; internal set; }
        public PrototypeItemLocation Location { get; }
        public long OwnerId { get; }
        public long CycleId { get; }
        public MapCell Cell { get; }
        public PrototypeItemState(long id, string resource, int quantity, PrototypeItemLocation location, MapCell cell, long owner = 0, long cycle = 0)
        {
            if (id <= 0 || string.IsNullOrWhiteSpace(resource) || quantity <= 0 || !Enum.IsDefined(typeof(PrototypeItemLocation), location) || (location == PrototypeItemLocation.Ground ? owner != 0 || cycle != 0 : owner <= 0 || cycle <= 0)) throw new ArgumentException("Invalid item.");
            Id = id; ResourceId = resource; Quantity = quantity; Location = location; Cell = cell; OwnerId = owner; CycleId = cycle;
        }
    }
}
