using System;
namespace DoomInc.Prototype
{
    public sealed class PrototypeSessionManager : IDisposable
    {
        public PrototypeSession Current { get; private set; }
        public long Generation { get; private set; }
        public PrototypeSession New(PrototypeDefinitionCatalog catalog) => Publish(PrototypeSessionFactory.Create(catalog, Generation + 1));
        public PrototypeSession New(PrototypeDefinitionCatalog catalog, PrototypeStartRequest start) => Publish(PrototypeSessionFactory.Create(catalog, Generation + 1, start));
        public PrototypeSession Restore(PrototypeDefinitionCatalog catalog, PrototypeSessionSnapshot snapshot) => Publish(PrototypeSessionRestorer.Restore(catalog, snapshot, Generation + 1));
        private PrototypeSession Publish(PrototypeSession candidate)
        { var old = Current; Current = candidate; Generation = candidate.Generation; old?.Dispose(); return candidate; }
        public void Dispose() { Current?.Dispose(); Current = null; Generation++; }
    }
}
