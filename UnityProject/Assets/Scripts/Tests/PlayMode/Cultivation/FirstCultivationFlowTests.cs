#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using DoomInc.Prototype;
using NUnit.Framework;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object=UnityEngine.Object;
namespace DoomInc.Tests.Cultivation.Play
{
    public sealed class FirstCultivationFlowTests
    {
        private PrototypeLaboratoryEntry entry;
        private bool tutorial;
        private UnityEngine.Localization.Locale locale;
        [UnitySetUp] public IEnumerator SetUp()
        {
            tutorial=PrototypeTutorialSettings.Enabled; PrototypeTutorialSettings.Set(true);
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Diagnostics/Cultivation/FirstCultivation.unity",new LoadSceneParameters(LoadSceneMode.Single));
            entry=Object.FindFirstObjectByType<PrototypeLaboratoryEntry>(); entry.enabled=false;
            entry.SaveRootOverride=Path.GetFullPath("Temp/PLAN-047-Saves/PlayTests/"+Guid.NewGuid().ToString("N")); entry.enabled=true;
            for(int i=0;i<300&&!entry.Ready&&entry.InitializationError==null;i++)yield return null;
            Assert.That(entry.InitializationError,Is.Null); Assert.That(entry.Ready,Is.True); locale=LocalizationSettings.SelectedLocale;
            entry.GetComponent<WorldUpdateDriver>().enabled=false;
        }
        [UnityTearDown] public IEnumerator TearDown() { PrototypeTutorialSettings.Set(tutorial);LocalizationSettings.SelectedLocale=locale;if(entry!=null)entry.enabled=false;yield return null; }
        private void Click(string name)
        {
            var b=entry.FirstView.GetComponentsInChildren<Button>(true).Single(v=>v.name==name);
            Assert.That(b.gameObject.activeInHierarchy&&b.interactable,Is.True,name);
            ExecuteEvents.Execute(b.gameObject,new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left},ExecuteEvents.pointerClickHandler);entry.Advance(0);
        }
        private void FinishDialogue() { for(int i=0;i<10&&entry.Session.Dialogue.Current!=null;i++)Click("Next"); }
        [UnityTest] public IEnumerator DialogueSelectionCultivationAndFileRestoreUseActualViews()
        {
            Assert.That(entry.CharacterViewCount,Is.EqualTo(2));Assert.That(entry.CreatureViewCount,Is.Zero);Assert.That(entry.Session.Facilities.Count,Is.Zero);
            entry.Advance(5);Assert.That(entry.Session.GameSeconds,Is.Zero);FinishDialogue();
            Assert.That(entry.Session.Progress.HighlightAssistant,Is.True);
            var a=entry.Session.Characters.FindRole(CharacterRole.Assistant);var center=entry.Session.Map.Find(a.Id).Cell.Center;
            Assert.That(entry.SelectionInput.SelectAt(entry.Session,center,true),Is.EqualTo(-1));
            long selected=entry.SelectionInput.SelectAt(entry.Session,center,false);Assert.That(selected,Is.EqualTo(a.Id));entry.Select(selected);entry.Advance(0);Click("Cultivate");
            Assert.That(entry.Session.Cycle,Is.Not.Null);
            for(int i=0;i<2000&&!entry.Session.Cycle.Consumed;i++)entry.Advance(.05f);
            Assert.That(entry.Session.Cycle.Consumed,Is.True);entry.Save();Assert.That(entry.Saves.LastError,Is.Null);var cycle=entry.Session.Cycle.Id;entry.Load();
            Assert.That(entry.Session.Cycle.Id,Is.EqualTo(cycle));
            for(int i=0;i<500&&!entry.Session.Progress.FirstBirthComplete;i++)entry.Advance(.05f);
            yield return null;
            Assert.That(entry.CreatureViewCount,Is.EqualTo(1));Assert.That(entry.Session.Creatures.Count,Is.EqualTo(1));Assert.That(entry.Session.SimulationPaused,Is.False);
            var born=entry.Session.Creatures.States.Single();entry.Select(born.Id);entry.Advance(0);
            Assert.That(entry.FirstView.GetComponentsInChildren<TMP_Text>().Any(t=>t.text.Contains(born.CurrentHealth.ToString())),Is.True);
            Click("Dismiss");Assert.That(entry.Session.Progress.BirthNotificationVisible,Is.False);
            entry.Save();entry.Load();entry.Advance(0);Assert.That(entry.Session.Progress.BirthNotificationVisible,Is.False);Assert.That(entry.CreatureViewCount,Is.EqualTo(1));
        }
        [UnityTest] public IEnumerator LocaleSwitchAndTutorialPreferenceSurviveNewSession()
        {
            FinishDialogue();Click("TutorialOption");Assert.That(PrototypeTutorialSettings.Enabled,Is.False);
            entry.NewSession();entry.Advance(0);Assert.That(entry.Session.Progress.TutorialEnabled,Is.False);Assert.That(entry.Session.Dialogue.Current,Is.Not.Null);FinishDialogue();
            foreach(string code in new[]{"ko","en"})
            {
                LocalizationSettings.SelectedLocale=LocalizationSettings.AvailableLocales.GetLocale(code);yield return LocalizationSettings.StringDatabase.GetTableAsync("PrototypeWorld");entry.Advance(0);
                var b=entry.FirstView.GetComponentsInChildren<Button>(true).Single(v=>v.name=="TutorialOption");
                Assert.That(b.GetComponentInChildren<TMP_Text>().text,Is.EqualTo(code=="ko"?"튜토리얼: 꺼짐":"Tutorial: Off"));
                Assert.That(entry.FirstView.GetComponentsInChildren<TMP_Text>().All(t=>!t.text.Contains("No translation found")),Is.True);
            }
        }
        [UnityTest] public IEnumerator SessionReplacementAndHiddenViewsKeepSingleOwnership()
        {
            FinishDialogue();var old=entry.Session;var a=old.Characters.FindRole(CharacterRole.Assistant);entry.Session.Cultivation.Start(a.Id);
            var v=Object.FindObjectsByType<PrototypeCharacterView>(FindObjectsSortMode.None).Single(x=>x.State.Id==a.Id);v.gameObject.SetActive(false);
            for(int i=0;i<1000&&!old.Progress.FirstBirthComplete;i++)entry.Advance(.1f);Assert.That(old.Progress.FirstBirthComplete,Is.True);
            entry.NewSession();entry.Advance(0);yield return null;Assert.That(old.Disposed,Is.True);Assert.That(entry.CharacterViewCount,Is.EqualTo(2));Assert.That(entry.CreatureViewCount,Is.Zero);Assert.That(entry.Session.Cycle,Is.Null);
            entry.enabled=false;yield return null;entry.enabled=true;for(int i=0;i<300&&!entry.Ready;i++)yield return null;
            Assert.That(entry.CharacterViewCount,Is.EqualTo(2));Assert.That(entry.CreatureViewCount,Is.Zero);
        }
    }
}
#endif
