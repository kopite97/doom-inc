using System;
using DoomInc.Prototype;
using DoomInc.Prototype.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
namespace DoomInc.Tests.World
{
    internal sealed class WorldFixture : IDisposable
    {
        public PrototypeMapDefinition Definition;
        public PrototypeDefinitionCatalog Catalog;
        public PrototypeSessionManager Sessions = new PrototypeSessionManager();
        public PrototypeSession Session => Sessions.Current;
        public WorldFixture(int size = 32)
        {
            Definition = ScriptableObject.CreateInstance<PrototypeMapDefinition>(); var so = new SerializedObject(Definition); so.FindProperty("width").intValue = size; so.FindProperty("height").intValue = size; so.ApplyModifiedPropertiesWithoutUndo();
            Catalog = new PrototypeDefinitionCatalog(Definition, new[] { AssetDatabase.LoadAssetAtPath<CreatureBalanceDefinition>(PrefabAuthoringSetup.CreatureBalancePath) }, new[] { AssetDatabase.LoadAssetAtPath<FacilityBalanceDefinition>(PrefabAuthoringSetup.FacilityBalancePath) }, Array.Empty<NaturalObjectDefinition>());
            Sessions.New(Catalog);
        }
        public long Creature(int x = 2, int y = 2) => Session.AddCreature("mint-creature", new MapCell(x, y));
        public void Dispose() { Sessions.Dispose(); UnityEngine.Object.DestroyImmediate(Definition); }
    }
    public sealed class MapSpatialTests
    {
        [Test] public void BoundsOverlapAndRemovalAreAtomic()
        {
            using (var f = new WorldFixture())
            {
                long id = f.Session.AddFacility("cultivation-facility", new RectInt(7, 7, 3, 3)); long version = f.Session.Map.TraversalVersion;
                Assert.Throws<InvalidOperationException>(() => f.Session.AddFacility("cultivation-facility", new RectInt(9, 9, 2, 2)));
                Assert.Throws<ArgumentException>(() => f.Session.AddFacility("cultivation-facility", new RectInt(31, 31, 2, 2)));
                Assert.That(f.Session.Map.TraversalVersion, Is.EqualTo(version)); Assert.That(f.Session.Map.Count, Is.EqualTo(1));
                f.Session.Remove(id); f.Session.Remove(id); Assert.That(f.Session.Map.IsWalkable(new MapCell(8, 8)), Is.True);
            }
        }
        [Test] public void CreaturesShareCellsButCannotOverlapStaticOccupancy()
        {
            using (var f = new WorldFixture())
            {
                f.Creature(); f.Creature(); Assert.That(f.Session.Map.Count, Is.EqualTo(2));
                Assert.Throws<InvalidOperationException>(() => f.Session.AddFacility("cultivation-facility", new RectInt(2, 2, 1, 1)));
                Assert.Throws<InvalidOperationException>(() => f.Session.Commands.SetTerrain(new MapCell(2, 2), true));
                f.Session.AddFacility("cultivation-facility", new RectInt(3, 3, 1, 1));
                Assert.Throws<InvalidOperationException>(() => f.Creature(3, 3));
            }
        }
    }
}
