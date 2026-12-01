using System;
using System.Collections.Generic;
using DoomInc.Prototype;
using DoomInc.Prototype.Editor;
using NUnit.Framework;
namespace DoomInc.Tests.Cultivation
{
    public sealed class IndividualStatsTests
    {
        [Test] public void IndependentDrawsCoverRangeAndTraitBoundary()
        {
            var d=FirstCultivationSetup.Catalog().Cultivation.Creature;
            var q=new Queue<double>(new[]{0.0,.999999,.249999});var a=CreatureStatFactory.Generate(d,q.Dequeue);
            Assert.That(a.BirthValues.maximumHealth,Is.EqualTo(90));Assert.That(a.BirthValues.movementSpeed,Is.EqualTo(2.2).Within(.00001));Assert.That(a.TraitId,Is.EqualTo("swift"));Assert.That(a.MovementSpeed,Is.EqualTo(a.BirthValues.movementSpeed*1.1f));
            q=new Queue<double>(new[]{.999999,0.0,.25});var b=CreatureStatFactory.Generate(d,q.Dequeue);
            Assert.That(b.BirthValues.maximumHealth,Is.EqualTo(110));Assert.That(b.BirthValues.movementSpeed,Is.EqualTo(1.8f));Assert.That(b.TraitId,Is.Empty);
        }
        [Test] public void HealthAndTraitEffectsDoNotMutateOtherInstancesOrDefinition()
        {
            var d=FirstCultivationSetup.Catalog().Cultivation.Creature;var birth=new BaseStatValues(95,2);
            var a=new CreatureRuntimeState(d,1,new IndividualStatsState(birth,d.BirthTrait),95);var b=new CreatureRuntimeState(d,2,new IndividualStatsState(birth),95);
            a.ApplyDamage(7);Assert.That(a.CurrentHealth,Is.EqualTo(88));Assert.That(b.CurrentHealth,Is.EqualTo(95));Assert.That(d.MaximumHealth,Is.EqualTo(100));Assert.That(d.MovementSpeed,Is.EqualTo(2));
            var restored=CreatureStatFactory.Restore(d,a.Stats.BirthValues,a.Stats.TraitId);Assert.That(restored.MovementSpeed,Is.EqualTo(a.Stats.MovementSpeed));Assert.That(restored.BirthValues.movementSpeed,Is.EqualTo(2));
        }
        [Test] public void UnknownTraitAndInvalidStatsAreRejected()
        {
            var d=FirstCultivationSetup.Catalog().Cultivation.Creature;
            Assert.Throws<ArgumentException>(()=>CreatureStatFactory.Restore(d,new BaseStatValues(100,2),"missing"));
            Assert.Throws<ArgumentException>(()=>CreatureStatFactory.Restore(d,new BaseStatValues(100,float.NaN),""));
            Assert.Throws<ArgumentException>(()=>CreatureStatFactory.Restore(d,new BaseStatValues(111,2),""));
        }
        [Test] public void AmbientRandomDoesNotChangeBirthSequence()
        {
            using(var a=FirstCultivationTests.New())using(var b=FirstCultivationTests.New())
            { for(int i=0;i<13;i++)a.AmbientRandom.NextUnit();Assert.That(a.BirthRandom.NextUnit(),Is.EqualTo(b.BirthRandom.NextUnit())); }
        }
    }
}
