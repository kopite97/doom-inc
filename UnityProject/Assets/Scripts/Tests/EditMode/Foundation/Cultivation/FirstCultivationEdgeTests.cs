using System;
using System.IO;
using System.Linq;
using DoomInc.Prototype;
using DoomInc.Prototype.Editor;
using NUnit.Framework;
namespace DoomInc.Tests.Cultivation
{
    public sealed class FirstCultivationEdgeTests
    {
        [Test] public void BlockedSourceWaitsAndTraversalChangeResumesSameCycle()
        {
            using(var s=FirstCultivationTests.New())
            {
                FirstCultivationTests.FinishDialogue(s);var a=FirstCultivationTests.Assistant(s);var n=s.Naturals.Single(x=>x.Definition.Resource!=null);var c=s.Map.Find(n.Id).Cell;
                var cells=new[]{new MapCell(c.X-1,c.Y),new MapCell(c.X+1,c.Y),new MapCell(c.X,c.Y-1),new MapCell(c.X,c.Y+1)};
                foreach(var cell in cells)s.Commands.SetTerrain(cell,true);
                s.Cultivation.Start(a.Id);long cycle=s.Cycle.Id;uint random=s.BirthRandom.State;new WorldUpdateManager(s).Tick(1);
                Assert.That(a.Work.WaitReason,Is.EqualTo(CultivationWaitReason.NoPath));Assert.That(n.Remaining,Is.EqualTo(50));Assert.That(s.BirthRandom.State,Is.EqualTo(random));
                s.Commands.SetTerrain(cells[0],false);FirstCultivationTests.Until(s,()=>s.Progress.FirstBirthComplete);Assert.That(s.Cycle.Id,Is.EqualTo(cycle));Assert.That(n.Remaining,Is.EqualTo(40));
            }
        }
        [Test] public void UnreachableNearestWorkCellFallsBackToAnotherSide()
        {
            using(var s=FirstCultivationTests.New())
            {
                FirstCultivationTests.FinishDialogue(s);var n=s.Naturals.Single(x=>x.Definition.Resource!=null);var c=s.Map.Find(n.Id).Cell;
                foreach(var wall in new[]{new MapCell(c.X-2,c.Y),new MapCell(c.X-1,c.Y-1),new MapCell(c.X-1,c.Y+1)})s.Commands.SetTerrain(wall,true);
                var a=FirstCultivationTests.Assistant(s);s.Cultivation.Start(a.Id);FirstCultivationTests.Until(s,()=>s.Progress.FirstBirthComplete);
                Assert.That(s.Map.Find(a.Id).Cell,Is.Not.EqualTo(new MapCell(c.X-1,c.Y)));Assert.That(n.Remaining,Is.EqualTo(40));
            }
        }
        [Test] public void DepletedSourcePreservesPartialMaterialAndContinuesAtNextSource()
        {
            using(var s=FirstCultivationTests.New())
            {
                FirstCultivationTests.FinishDialogue(s);var first=s.Naturals.Single(x=>x.Definition.Resource!=null);var cell=s.Map.Find(first.Id).Cell;
                long second=s.AddNatural(first.Definition.DefinitionId,new MapCell(cell.X+2,cell.Y));var snapshot=PrototypeSessionSnapshot.Capture(s);snapshot.entities.Single(e=>e.id==first.Id).value=3;
                using(var restored=PrototypeSessionRestorer.Restore(s.Catalog,snapshot,2))
                {
                    restored.Cultivation.Start(FirstCultivationTests.Assistant(restored).Id);FirstCultivationTests.Until(restored,()=>restored.FindNatural(first.Id).Remaining==0);
                    using(var final=PrototypeSessionRestorer.Restore(restored.Catalog,PrototypeSessionSnapshot.Capture(restored),3))
                    { FirstCultivationTests.Until(final,()=>final.Progress.FirstBirthComplete);Assert.That(final.FindNatural(second).Remaining,Is.EqualTo(43));Assert.That(final.Creatures.Count,Is.EqualTo(1)); }
                }
            }
        }
        [Test] public void RemovedPartialSourceCanSaveAndResumeWithReplacement()
        {
            using(var s=FirstCultivationTests.New())
            {
                FirstCultivationTests.FinishDialogue(s);var a=FirstCultivationTests.Assistant(s);s.Cultivation.Start(a.Id);
                FirstCultivationTests.Until(s,()=>s.Items.Find(s.Cycle.ItemId)?.Quantity>=3);var n=s.FindNatural(a.Work.SourceId);var c=s.Map.Find(n.Id).Cell;string definition=n.Definition.DefinitionId;int gathered=s.Items.Find(s.Cycle.ItemId).Quantity;
                s.Remove(n.Id);
                using(var restored=PrototypeSessionRestorer.Restore(s.Catalog,PrototypeSessionSnapshot.Capture(s),2))
                {
                    new WorldUpdateManager(restored).Tick(1);Assert.That(FirstCultivationTests.Assistant(restored).Work.WaitReason,Is.EqualTo(CultivationWaitReason.NoMaterial));
                    long replacement=restored.AddNatural(definition,c);FirstCultivationTests.Until(restored,()=>restored.Progress.FirstBirthComplete);
                    Assert.That(restored.FindNatural(replacement).Remaining,Is.EqualTo(50-(10-gathered)));Assert.That(restored.Creatures.Count,Is.EqualTo(1));
                }
            }
        }
        [Test] public void EffectiveIndividualSpeedChangesActualMovement()
        {
            using(var s=FirstCultivationTests.New())
            {
                FirstCultivationTests.FinishDialogue(s);var d=s.Catalog.Cultivation.Creature;
                var slow=new CreatureRuntimeState(d,90001,new IndividualStatsState(new BaseStatValues(100,1.8f)),100);
                var fast=new CreatureRuntimeState(d,90002,new IndividualStatsState(new BaseStatValues(100,2.2f),d.BirthTrait),100);
                s.Creatures.Add(slow,new MapCell(120,120));s.Creatures.Add(fast,new MapCell(120,121));
                s.Creatures.RequestMove(slow.Id,new MapCell(125,120));s.Creatures.RequestMove(fast.Id,new MapCell(125,121));
                s.Paths.Tick(1);s.Creatures.Tick(1);
                Assert.That(s.Creatures.DisplayPosition(fast.Id).x-s.Creatures.DisplayPosition(slow.Id).x,Is.EqualTo(2.2f*1.1f-1.8f).Within(.001));
            }
        }
        [Test] public void DialogueTimeDoesNotCountTowardFiveMinuteAutosaveAndWriteFailurePreservesCycle()
        {
            var catalog=FirstCultivationSetup.Catalog();using(var manager=new PrototypeSessionManager())
            {
                var s=manager.New(catalog);string root=Path.GetFullPath("Temp/PLAN-047-Saves/Tests/"+Guid.NewGuid().ToString("N"));var store=new PrototypeSaveStore(root,catalog);var saves=new PrototypeSaveManager(manager,store);
                saves.Tick(400);Assert.That(saves.SuccessCount,Is.Zero);Assert.That(saves.SinceSuccess,Is.Zero);
                FirstCultivationTests.FinishDialogue(s);s.Cultivation.Start(FirstCultivationTests.Assistant(s).Id);saves.Tick(299);Assert.That(saves.SuccessCount,Is.Zero);saves.Tick(1);Assert.That(saves.SuccessCount,Is.EqualTo(1));
                string directory=Path.Combine(root,s.RunId);string before=File.ReadAllText(Path.Combine(directory,"current.json"));long cycle=s.Cycle.Id;
                using(var locked=new FileStream(Path.Combine(directory,"pending.json"),FileMode.Create,FileAccess.ReadWrite,FileShare.None))Assert.That(saves.Save(),Is.False);
                Assert.That(File.ReadAllText(Path.Combine(directory,"current.json")),Is.EqualTo(before));Assert.That(s.Cycle.Id,Is.EqualTo(cycle));Assert.That(saves.Save(),Is.True);
            }
        }
    }
}
