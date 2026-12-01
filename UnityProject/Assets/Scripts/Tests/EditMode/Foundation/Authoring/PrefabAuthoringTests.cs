using System;
using DoomInc.Prototype;
using DoomInc.Prototype.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DoomInc.Tests
{
    public sealed class PrefabAuthoringTests
    {
        [Test]
        public void SharedDefinitionsDoNotShareHealthOrDurability()
        {
            var creature = AssetDatabase.LoadAssetAtPath<CreatureBalanceDefinition>(PrefabAuthoringSetup.CreatureBalancePath);
            var facility = AssetDatabase.LoadAssetAtPath<FacilityBalanceDefinition>(PrefabAuthoringSetup.FacilityBalancePath);
            string beforeCreature = EditorJsonUtility.ToJson(creature);
            string beforeFacility = EditorJsonUtility.ToJson(facility);
            var a = new CreatureRuntimeState(creature); var b = new CreatureRuntimeState(creature);
            var x = new FacilityRuntimeState(facility); var y = new FacilityRuntimeState(facility);
            a.ApplyDamage(17); x.ApplyDamage(23);
            Assert.That(a.CurrentHealth, Is.EqualTo(creature.MaximumHealth - 17));
            Assert.That(b.CurrentHealth, Is.EqualTo(creature.MaximumHealth));
            Assert.That(x.CurrentDurability, Is.EqualTo(facility.MaximumDurability - 23));
            Assert.That(y.CurrentDurability, Is.EqualTo(facility.MaximumDurability));
            Assert.That(EditorJsonUtility.ToJson(creature), Is.EqualTo(beforeCreature));
            Assert.That(EditorJsonUtility.ToJson(facility), Is.EqualTo(beforeFacility));
            Assert.That(new CreatureRuntimeState(creature).CurrentHealth, Is.EqualTo(b.CurrentHealth));
            Assert.That(new FacilityRuntimeState(facility).CurrentDurability, Is.EqualTo(y.CurrentDurability));
            Assert.Throws<ArgumentOutOfRangeException>(() => a.ApplyDamage(-1));
            a.ApplyDamage(int.MaxValue); Assert.That(a.CurrentHealth, Is.Zero);
        }

        [Test]
        public void MissingOrInvalidDefinitionsFailExplicitly()
        {
            Assert.Throws<ArgumentNullException>(() => new CreatureRuntimeState(null));
            Assert.Throws<ArgumentNullException>(() => new FacilityRuntimeState(null));
            var creature = ScriptableObject.CreateInstance<CreatureBalanceDefinition>();
            var facility = ScriptableObject.CreateInstance<FacilityBalanceDefinition>();
            try
            {
                Assert.Throws<InvalidOperationException>(() => new CreatureRuntimeState(creature));
                Assert.Throws<InvalidOperationException>(() => new FacilityRuntimeState(facility));
            }
            finally { Object.DestroyImmediate(creature); Object.DestroyImmediate(facility); }
        }

        [Test]
        public void FrameTimingMatchesDeliveredArtAndMissingFrameIsRejected()
        {
            var creature = AssetDatabase.LoadAssetAtPath<SpriteAnimationSet>(PrefabAuthoringSetup.CreatureAnimationPath);
            var facility = AssetDatabase.LoadAssetAtPath<SpriteAnimationSet>(PrefabAuthoringSetup.FacilityAnimationPath);
            Assert.That(creature.FrameCount(SpriteMotion.Idle), Is.EqualTo(4));
            Assert.That(creature.FrameCount(SpriteMotion.Work), Is.EqualTo(6));
            Assert.That(creature.FrameSeconds(SpriteMotion.Idle), Is.EqualTo(.25f));
            Assert.That(creature.FrameSeconds(SpriteMotion.Work), Is.EqualTo(.12f));
            Assert.That(facility.FrameCount(SpriteMotion.Work), Is.EqualTo(8));
            Assert.That(facility.FrameSeconds(SpriteMotion.Work), Is.EqualTo(.15f));
            var copy = Object.Instantiate(creature);
            try
            {
                var so = new SerializedObject(copy);
                so.FindProperty("workFrames").GetArrayElementAtIndex(0).objectReferenceValue = null;
                so.ApplyModifiedPropertiesWithoutUndo();
                Assert.Throws<InvalidOperationException>(() => copy.Validate());
            }
            finally { Object.DestroyImmediate(copy); }
        }

        [Test]
        public void PrefabReferencesLoadAndMissingDefinitionFails()
        {
            PrefabAuthoringSetup.ValidateAssets();
            var root = PrefabUtility.LoadPrefabContents(PrefabAuthoringSetup.CreaturePath);
            try
            {
                var view = root.GetComponent<PrototypeCreatureView>();
                PrefabAuthoringSetup.SetReference(view, "definition", null);
                Assert.Throws<InvalidOperationException>(() => view.ValidateBindings());
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        [Test]
        public void EditingLinkedBalanceChangesNewInstancesAndRestoresAsset()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabAuthoringSetup.CreaturePath);
            var definition = prefab.GetComponent<PrototypeCreatureView>().Definition;
            var so = new SerializedObject(definition);
            int original = definition.MaximumHealth;
            try
            {
                so.FindProperty("maximumHealth").intValue = original + 7;
                so.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.SaveAssetIfDirty(definition);
                Assert.That(new CreatureRuntimeState(definition).CurrentHealth, Is.EqualTo(original + 7));
                Assert.That(prefab.GetComponent<PrototypeCreatureView>().Definition, Is.SameAs(definition));
            }
            finally
            {
                so.Update(); so.FindProperty("maximumHealth").intValue = original;
                so.ApplyModifiedPropertiesWithoutUndo(); AssetDatabase.SaveAssetIfDirty(definition);
            }
        }

        [Test]
        public void RepeatedSetupPreservesEditedValuesAndAssetGuids()
        {
            string guid = AssetDatabase.AssetPathToGUID(PrefabAuthoringSetup.CreaturePath);
            var definition = AssetDatabase.LoadAssetAtPath<CreatureBalanceDefinition>(PrefabAuthoringSetup.CreatureBalancePath);
            var so = new SerializedObject(definition); int original = definition.HoldingCost;
            try
            {
                so.FindProperty("holdingCost").intValue = original + 2;
                so.ApplyModifiedPropertiesWithoutUndo(); AssetDatabase.SaveAssetIfDirty(definition);
                PrefabAuthoringSetup.CreateMissing();
                Assert.That(definition.HoldingCost, Is.EqualTo(original + 2));
                Assert.That(AssetDatabase.AssetPathToGUID(PrefabAuthoringSetup.CreaturePath), Is.EqualTo(guid));
            }
            finally
            {
                so.Update(); so.FindProperty("holdingCost").intValue = original;
                so.ApplyModifiedPropertiesWithoutUndo(); AssetDatabase.SaveAssetIfDirty(definition);
            }
        }
    }
}
