using System;
using System.Linq;
using DoomInc.Prototype;
using DoomInc.Prototype.Editor;
using NUnit.Framework;
namespace DoomInc.Tests.Cultivation
{
    public sealed class FirstCultivationTests
    {
        internal static PrototypeSession New(bool tutorial = false, uint seed = 42, float harvest = 1, float cultivation = 1)
        {
            var c = FirstCultivationSetup.Catalog();
            return PrototypeSessionFactory.Create(c, 1, new PrototypeStartRequest(c.Cultivation.Assistant.BaseStats,harvest,cultivation,tutorial,seed));
        }
        internal static void FinishDialogue(PrototypeSession s) { for (int i=0;i<10 && s.Dialogue.Current!=null;i++) s.Dialogue.Next(); Assert.That(s.Dialogue.Current,Is.Null); }
        internal static void Until(PrototypeSession s, Func<bool> done, double dt=.1)
        { var update=new WorldUpdateManager(s); for(int i=0;i<2000&&!done();i++)update.Tick(dt);Assert.That(done(),Is.True,"Progress timeout"); }
        internal static CharacterRuntimeState Assistant(PrototypeSession s)=>s.Characters.FindRole(CharacterRole.Assistant);
        [Test] public void StartsWithTwoHumansAndNoFacilityOrCreature()
        {
            using(var s=New()) { Assert.That(s.Characters.Count,Is.EqualTo(2));Assert.That(s.Creatures.Count,Is.Zero);Assert.That(s.Facilities.Count,Is.Zero);Assert.That(s.Items.States.Sum(i=>i.Quantity),Is.EqualTo(30));Assert.That(s.Naturals.Where(n=>n.Definition.Resource==s.Catalog.Cultivation.Biomass).Sum(n=>n.Remaining),Is.EqualTo(50));Assert.That(s.Dialogue.Current,Is.EqualTo(s.Catalog.Cultivation.Meeting)); }
        }
        [Test] public void OneInstructionProducesExactlyOneCreatureAndConsumesTenOnce()
        {
            using(var s=New())
            {
                var a=Assistant(s);Assert.That(s.Cultivation.Start(a.Id),Is.EqualTo(FirstCultivationResult.Unavailable));FinishDialogue(s);
                Assert.That(s.Cultivation.Start(a.Id),Is.EqualTo(FirstCultivationResult.Accepted));var id=s.Cycle.Id;
                Assert.That(s.Cultivation.Start(a.Id),Is.EqualTo(FirstCultivationResult.AlreadyStarted));Assert.That(s.Cycle.Id,Is.EqualTo(id));
                Until(s,()=>s.Progress.FirstBirthComplete);var random=s.BirthRandom.State;var next=s.NextId;
                Assert.That(s.Creatures.Count,Is.EqualTo(1));Assert.That(s.HoldingCost,Is.EqualTo(1));Assert.That(s.Cycle.ReservedCost,Is.Zero);Assert.That(s.Cycle.Consumed,Is.True);
                Assert.That(s.Naturals.Where(n=>n.Definition.Resource!=null).Sum(n=>n.Remaining),Is.EqualTo(40));Assert.That(s.Items.States.All(i=>i.Location==PrototypeItemLocation.Ground),Is.True);
                Assert.That(s.Cultivation.Start(a.Id),Is.EqualTo(FirstCultivationResult.Complete));new WorldUpdateManager(s).Tick(30);
                Assert.That(s.BirthRandom.State,Is.EqualTo(random));Assert.That(s.NextId,Is.EqualTo(next));Assert.That(s.Creatures.Count,Is.EqualTo(1));Assert.That(s.SimulationPaused,Is.False);
            }
        }
        [Test] public void DialogueAndUserPauseHaveIndependentLifetime()
        {
            using(var s=New(true))
            {
                var update=new WorldUpdateManager(s);update.Tick(10);Assert.That(s.GameSeconds,Is.Zero);
                s.Paused=true;FinishDialogue(s);Assert.That(s.SimulationPaused,Is.True);Assert.That(s.Progress.HighlightAssistant,Is.True);
                s.Paused=false;Assert.That(s.Cultivation.Start(Assistant(s).Id),Is.EqualTo(FirstCultivationResult.Accepted));update.Tick(1);double time=s.GameSeconds;
                s.Paused=true;var json=PrototypeSaveCodec.Encode(PrototypeSessionSnapshot.Capture(s),"test",DateTimeOffset.UnixEpoch);update.Tick(10);
                Assert.That(s.GameSeconds,Is.EqualTo(time));Assert.That(PrototypeSaveCodec.Encode(PrototypeSessionSnapshot.Capture(s),"test",DateTimeOffset.UnixEpoch),Is.EqualTo(json));
            }
        }
        [Test] public void TutorialOffStillShowsMeetingAndReenableStartsGuide()
        {
            using(var s=New(false)) { FinishDialogue(s);Assert.That(s.Progress.GuideComplete,Is.False);s.Dialogue.SetTutorial(true);Assert.That(s.Dialogue.Current,Is.EqualTo(s.Catalog.Cultivation.Guide));s.Dialogue.SetTutorial(false);Assert.That(s.Dialogue.Current,Is.Null);Assert.That(s.Cultivation.Start(Assistant(s).Id),Is.EqualTo(FirstCultivationResult.Accepted)); }
        }
        [Test] public void SourceShortageRejectsWithoutAllocatingOrReserving()
        {
            using(var s=New()) { FinishDialogue(s);foreach(var n in s.Naturals.Where(n=>n.Definition.Resource!=null).ToArray())s.Remove(n.Id);long next=s.NextId;Assert.That(s.Cultivation.Start(Assistant(s).Id),Is.EqualTo(FirstCultivationResult.NoMaterial));Assert.That(s.Cycle,Is.Null);Assert.That(s.NextId,Is.EqualTo(next)); }
        }
        [Test] public void BlockedBirthPreservesRandomAndResumesSameCycle()
        {
            using(var s=New())
            {
                FinishDialogue(s);s.Cultivation.Start(Assistant(s).Id);Until(s,()=>s.Cycle.Phase==PortableCultivationPhase.Cultivating);
                var cell=s.Map.Find(Assistant(s).Id).Cell;var blocked=new System.Collections.Generic.List<MapCell>();
                for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++)if(x!=0||y!=0){var p=new MapCell(cell.X+x,cell.Y+y);if(s.Map.IsWalkable(p)){s.Commands.SetTerrain(p,true);blocked.Add(p);}}
                uint random=s.BirthRandom.State;long next=s.NextId;new WorldUpdateManager(s).Tick(25);
                Assert.That(s.Creatures.Count,Is.Zero);Assert.That(s.BirthRandom.State,Is.EqualTo(random));Assert.That(s.NextId,Is.EqualTo(next));Assert.That(Assistant(s).Work.WaitReason,Is.EqualTo(CultivationWaitReason.NoBirthCell));
                s.Commands.SetTerrain(blocked[0],false);new WorldUpdateManager(s).Tick(.1);Assert.That(s.Creatures.Count,Is.EqualTo(1));
            }
        }
        [Test] public void WorkRatesAffectOnlyTheirOwnProgress()
        {
            using(var s=New(harvest:2,cultivation:3))
            {
                FinishDialogue(s);s.Cultivation.Start(Assistant(s).Id);Until(s,()=>Assistant(s).Work.Activity==AssistantActivity.Harvesting,.01);
                var update=new WorldUpdateManager(s);update.Tick(1);Assert.That(s.Items.Find(s.Cycle.ItemId).Quantity,Is.EqualTo(2));Assert.That(s.Cycle.Progress,Is.Zero);
                Until(s,()=>s.Cycle.Phase==PortableCultivationPhase.Cultivating,.01);update.Tick(1);Assert.That(s.Cycle.Progress,Is.EqualTo(3).Within(.0001));
            }
        }
        [Test] public void CultivationProgressIsIndependentOfFramePartition()
        {
            using(var a=New())using(var b=New())
            {
                foreach(var s in new[]{a,b}) { FinishDialogue(s);s.Cultivation.Start(Assistant(s).Id);Until(s,()=>s.Cycle.Phase==PortableCultivationPhase.Cultivating); }
                var ua=new WorldUpdateManager(a);var ub=new WorldUpdateManager(b);for(int i=0;i<300;i++)ua.Tick(1.0/60);for(int i=0;i<150;i++)ub.Tick(1.0/30);
                Assert.That(a.Cycle.Progress,Is.EqualTo(b.Cycle.Progress).Within(1e-8));
            }
        }
    }
}
