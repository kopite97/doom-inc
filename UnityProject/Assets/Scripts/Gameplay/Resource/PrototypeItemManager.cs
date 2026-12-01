using System;
using System.Collections.Generic;
namespace DoomInc.Prototype
{
    public sealed class PrototypeItemManager
    {
        private readonly Dictionary<long, PrototypeItemState> states = new Dictionary<long, PrototypeItemState>();
        private readonly PrototypeSession session;
        public IEnumerable<PrototypeItemState> States => states.Values;
        public PrototypeItemManager(PrototypeSession session) { this.session = session; }
        public PrototypeItemState Find(long id) => states.TryGetValue(id, out var item) ? item : null;
        internal void Add(PrototypeItemState item)
        {
            if (session.Disposed || !session.Catalog.Resources.ContainsKey(item.ResourceId) || !session.Map.Contains(item.Cell) || states.ContainsKey(item.Id)) throw new ArgumentException("Invalid item registration.");
            states.Add(item.Id, item);
        }
        internal void Consume(long id, int amount)
        {
            var item = Find(id);
            if (session.Disposed || item == null || item.Quantity != amount) throw new InvalidOperationException("Invalid portable consumption.");
            states.Remove(id);
        }
        internal void Clear() => states.Clear();
    }
}
