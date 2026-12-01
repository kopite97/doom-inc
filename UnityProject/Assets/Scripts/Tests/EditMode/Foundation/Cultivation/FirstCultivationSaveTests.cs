using System;
using System.IO;
using System.Linq;
using DoomInc.Prototype;
using NUnit.Framework;
namespace DoomInc.Tests.Cultivation
{
    public sealed class FirstCultivationSaveTests
    {
        [TestCase("dialogue")][TestCase("instruction")][TestCase("moving")][TestCase("harvesting")][TestCase("consumed")][TestCase("cultivating")][TestCase("before_birth")][TestCase("born")]
        public void RealFileRoundTripPreservesEachPhaseAndFinishesOnce(string phase)
        {
            using(var s=FirstCultivationTests.New())
            {
                if(phase!="dialogue")FirstCultivationTests.FinishDialogue(s);
                if(phase!="dialogue"&&phase!="instruction")
                {
                    s.Cultivation.Start(FirstCultivationTests.Assistant(s).Id);
                    FirstCultivationTests.Until(s,()=>Reached(s,phase),.05);
                }
                var snapshot=PrototypeSessionSnapshot.Capture(s);string root=Path.GetFullPath("Temp/PLAN-047-Saves/Tests/"+Guid.NewGuid().ToString("N"));var store=new PrototypeSaveStore(root,s.Catalog);store.Save(snapshot);
                using(var restored=PrototypeSessionRestorer.Restore(s.Catalog,store.Load(s.RunId,false,out _),2))
                {
                    Assert.That(restored.NextId,Is.EqualTo(s.NextId));Assert.That(restored.GameSeconds,Is.EqualTo(s.GameSeconds));Assert.That(restored.BirthRandom.State,Is.EqualTo(s.BirthRandom.State));
                    Assert.That(restored.Progress.DialogueId,Is.EqualTo(s.Progress.DialogueId));Assert.That(restored.Progress.DialogueLine,Is.EqualTo(s.Progress.DialogueLine));
                    Assert.That(restored.Naturals.Sum(n=>n.Remaining),Is.EqualTo(s.Naturals.Sum(n=>n.Remaining)));Assert.That(restored.Items.States.Sum(i=>i.Quantity),Is.EqualTo(s.Items.States.Sum(i=>i.Quantity)));
                    if(s.Cycle!=null) { Assert.That(restored.Cycle.Id,Is.EqualTo(s.Cycle.Id));Assert.That(restored.Cycle.Progress,Is.EqualTo(s.Cycle.Progress));Assert.That(restored.Cycle.Consumed,Is.EqualTo(s.Cycle.Consumed)); }
                    if(phase=="born") { var a=s.Creatures.States.Single();var b=restored.Creatures.States.Single();Assert.That(b.Stats.BirthValues,Is.EqualTo(a.Stats.BirthValues));Assert.That(b.Stats.TraitId,Is.EqualTo(a.Stats.TraitId));restored.Dialogue.DismissBirth(); }
                    FirstCultivationTests.FinishDialogue(restored);if(restored.Cycle==null)restored.Cultivation.Start(FirstCultivationTests.Assistant(restored).Id);
                    FirstCultivationTests.Until(restored,()=>restored.Progress.FirstBirthComplete);Assert.That(restored.Creatures.Count,Is.EqualTo(1));Assert.That(restored.Naturals.Sum(n=>n.Remaining),Is.EqualTo(40));
                    if(phase=="born")Assert.That(restored.Progress.BirthNotificationVisible,Is.False);
                }
            }
        }
        private static bool Reached(PrototypeSession s,string phase)
        {
            var a=FirstCultivationTests.Assistant(s);
            switch(phase) { case "moving":return a.Work.Activity==AssistantActivity.Moving;case "harvesting":return (s.Items.Find(s.Cycle.ItemId)?.Quantity??0)>=3;case "consumed":return s.Cycle.Consumed;case "cultivating":return s.Cycle.Progress>=5;case "before_birth":return s.Cycle.Progress>=19&&s.Cycle.Progress<20;case "born":return s.Progress.FirstBirthComplete;default:return true; }
        }
        [TestCase("id")][TestCase("trait")][TestCase("health")][TestCase("consumed")][TestCase("owner")][TestCase("missing")][TestCase("source")][TestCase("activity")]
        public void InvalidSnapshotsAreRejectedWithoutReplacingLiveSession(string fault)
        {
            using(var s=FirstCultivationTests.New())
            {
                FirstCultivationTests.FinishDialogue(s);s.Cultivation.Start(FirstCultivationTests.Assistant(s).Id);FirstCultivationTests.Until(s,()=>s.Items.States.Any(i=>i.Location==PrototypeItemLocation.PortableTool));
                var snap=PrototypeSessionSnapshot.Capture(s);var character=snap.entities.First(e=>e.kind==(int)SpatialKind.Character);
                switch(fault) { case "id":snap.firstCultivation.items[0].id=character.id;break;case "trait":character.traitId="bad";break;case "health":character.speed=float.NaN;break;case "consumed":snap.firstCultivation.cycle.consumed=true;break;case "owner":snap.firstCultivation.items.First(i=>i.location==1).ownerId=999999;break;case "missing":snap.firstCultivation=null;break;case "source":snap.entities.Single(e=>e.cycleId!=0).sourceId=0;break;case "activity":snap.entities.Single(e=>e.cycleId!=0).activity=(int)AssistantActivity.Complete;break; }
                Assert.That(()=>PrototypeSessionRestorer.Restore(s.Catalog,snap,2),Throws.Exception);Assert.That(s.Disposed,Is.False);Assert.That(s.Cycle.Consumed,Is.False);
            }
        }
        [Test] public void SchemaOneIsRefusedRatherThanInventingStats()
        {
            using(var s=FirstCultivationTests.New()) { string json=PrototypeSaveCodec.Encode(PrototypeSessionSnapshot.Capture(s),"signature",DateTimeOffset.UtcNow).Replace("\"schema\": 2","\"schema\": 1");Assert.Throws<NotSupportedException>(()=>PrototypeSaveCodec.Decode(json,"signature",s.RunId,out _)); }
        }
    }
}
