#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using DoomInc.Prototype;
using DoomInc.Prototype.Diagnostics;
using NUnit.Framework;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;
namespace DoomInc.Tests.World.Play
{
    public sealed class WorldFoundationPlayModeTests
    {
        private PrototypeLaboratoryEntry entry;
        private string root;
        [UnitySetUp] public IEnumerator SetUp()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Gameplay/Laboratory/PrototypeLaboratory.unity", new LoadSceneParameters(LoadSceneMode.Single));
            entry = Object.FindFirstObjectByType<PrototypeLaboratoryEntry>(); entry.enabled = false;
            root = Path.GetFullPath("Temp/PLAN-046-Saves/PlayTests/" + Guid.NewGuid().ToString("N")); entry.SaveRootOverride = root; entry.enabled = true;
            for (int i = 0; i < 300 && !entry.Ready && entry.InitializationError == null; i++) yield return null;
            Assert.That(entry.InitializationError, Is.Null); Assert.That(entry.Ready, Is.True);
            while (entry.Session.Dialogue.Current != null) entry.Session.Dialogue.Next();
        }
        private Button Button(string name) => entry.Hud.GetComponentsInChildren<Button>(true).Single(v => v.name == name);
        private void Click(string name) { var button = Button(name); ExecuteEvents.Execute(button.gameObject, new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left }, ExecuteEvents.pointerClickHandler); }
        [UnityTest] public IEnumerator ProductStartsWithoutDiagnosticEntitiesAndUiSaveLoadPreservesState()
        {
            Assert.That(entry.Session.Creatures.Count, Is.Zero); Assert.That(entry.Session.Facilities.Count, Is.Zero); Assert.That(entry.Session.Map.Count, Is.GreaterThan(300));
            long id = entry.Session.AddCreature("mint-creature", new MapCell(120, 120)); yield return null; entry.Select(id);
            Assert.That(entry.CreatureViewCount, Is.EqualTo(1)); Assert.That(entry.SelectionInput.SelectAt(entry.Session, new Vector2(120.5f, 120.5f), true), Is.EqualTo(-1));
            Assert.That(entry.SelectionInput.SelectAt(entry.Session, new Vector2(120.5f, 120.5f), false), Is.EqualTo(id));
            Click("Pause"); double frozen = entry.Session.GameSeconds; yield return new WaitForSecondsRealtime(.1f); Assert.That(entry.Session.GameSeconds, Is.EqualTo(frozen));
            Click("Save"); Assert.That(entry.Saves.SuccessCount, Is.EqualTo(1)); Assert.That(File.Exists(Path.Combine(root, entry.Session.RunId, "current.json")), Is.True);
            entry.Session.Creatures.Find(id).ApplyDamage(30); Click("Load"); yield return null;
            Assert.That(entry.Session.Creatures.Find(id).CurrentHealth, Is.EqualTo(100)); Assert.That(entry.SelectedId, Is.Zero); Assert.That(entry.CreatureViewCount, Is.EqualTo(1)); Assert.That(entry.Session.Paused, Is.True);
            Click("Pause"); yield return null; Assert.That(entry.Session.GameSeconds, Is.GreaterThan(frozen));
        }
        [UnityTest] public IEnumerator OneDriverAdvancesAnimationAndViewVisibilityDoesNotRemoveLogic()
        {
            long id = entry.Session.AddCreature("mint-creature", new MapCell(125, 125)); yield return null;
            var driver = entry.GetComponent<WorldUpdateDriver>(); driver.enabled = false;
            var view = Object.FindObjectsByType<PrototypeCreatureView>(FindObjectsSortMode.None).Single(v => v.State.Id == id); view.FramePlayer.Play(SpriteMotion.Idle); entry.Advance(.26f); Assert.That(view.FramePlayer.FrameIndex, Is.EqualTo(1));
            entry.Session.Paused = true; entry.Advance(.26f); Assert.That(view.FramePlayer.FrameIndex, Is.EqualTo(1));
            entry.Session.Paused = false; view.gameObject.SetActive(false); entry.Session.Creatures.RequestMove(id, new MapCell(128, 125)); for (int i = 0; i < 20; i++) entry.Advance(.1f);
            Assert.That(entry.Session.Map.Find(id).Cell, Is.EqualTo(new MapCell(128, 125))); Assert.That(entry.Session.Creatures.Count, Is.EqualTo(1));
            entry.Session.Remove(id); entry.Advance(0); yield return null; Assert.That(entry.CreatureViewCount, Is.Zero);
            driver.enabled = true; entry.enabled = false; yield return null; entry.enabled = true;
            for (int i = 0; i < 300 && !entry.Ready; i++) yield return null;
            Assert.That(entry.Ready, Is.True); Assert.That(entry.CreatureViewCount, Is.Zero); Assert.That(entry.SelectedId, Is.Zero);
        }
        [UnityTest] public IEnumerator BackupRecoveryRequiresConfirmationAndLocalizationRefreshes()
        {
            long id = entry.Session.AddCreature("mint-creature", new MapCell(125, 125)); entry.Session.Paused = true; Click("Save"); entry.Session.Creatures.Find(id).ApplyDamage(10); Click("Save");
            string current = Path.Combine(root, entry.Session.RunId, "current.json"); File.WriteAllText(current, "corrupt fixture");
            Click("Load"); Assert.That(entry.Hud.Recovery.Visible, Is.True); entry.Hud.Recovery.Close(); Assert.That(File.ReadAllText(current), Is.EqualTo("corrupt fixture")); Assert.That(entry.Session.Creatures.Find(id).CurrentHealth, Is.EqualTo(90));
            Click("Load"); entry.Hud.Recovery.Confirm(); yield return null; Assert.That(entry.Session.Creatures.Find(id).CurrentHealth, Is.EqualTo(100)); Assert.That(entry.Hud.Recovery.Visible, Is.False);
            var original = LocalizationSettings.SelectedLocale;
            foreach (string code in new[] { "en", "ko" })
            {
                LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale(code); yield return LocalizationSettings.StringDatabase.GetTableAsync("PrototypeWorld"); entry.Hud.Refresh();
                Assert.That(Button("Save").GetComponentInChildren<TMP_Text>().text, Is.EqualTo(code == "en" ? "Save" : "저장"));
            }
            LocalizationSettings.SelectedLocale = original;
        }
        [UnityTest] public IEnumerator FileFailureKeepsLiveStateAndBootstrapUsesCommonWorldInitialization()
        {
            long id = entry.Session.AddCreature("mint-creature", new MapCell(125, 125)); entry.Session.Paused = true; Click("Save"); string directory = Path.Combine(root, entry.Session.RunId); string current = File.ReadAllText(Path.Combine(directory, "current.json"));
            using (var locked = new FileStream(Path.Combine(directory, "pending.json"), FileMode.Create, FileAccess.ReadWrite, FileShare.None)) { Click("Save"); Assert.That(entry.Saves.LastError, Is.Not.Null); Assert.That(entry.Session.Creatures.Find(id), Is.Not.Null); }
            Assert.That(File.ReadAllText(Path.Combine(directory, "current.json")), Is.EqualTo(current)); Click("Save"); Assert.That(entry.Saves.LastError, Is.Null);
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Gameplay/Bootstrap/PrototypeBootstrap.unity", new LoadSceneParameters(LoadSceneMode.Single));
            var bootstrap = Object.FindFirstObjectByType<PrototypeBootstrap>(); for (int i = 0; i < 120 && !bootstrap.Ready; i++) yield return null;
            Assert.That(Object.FindFirstObjectByType<PrototypeLaboratoryEntry>(), Is.Null); bootstrap.OpenDevelopmentWorld(); yield return null;
            entry = Object.FindFirstObjectByType<PrototypeLaboratoryEntry>(); for (int i = 0; i < 300 && !entry.Ready; i++) yield return null;
            Assert.That(entry.Ready, Is.True); Assert.That(entry.Session.Creatures.Count, Is.Zero);
        }
        [UnityTest] public IEnumerator PreparationFailureCanRetryAndCameraRemainsClampedWhilePaused()
        {
            entry.enabled = false; var field = typeof(PrototypeLaboratoryEntry).GetField("mapDefinition", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var definition = field.GetValue(entry); field.SetValue(entry, null);
            LogAssert.Expect(LogType.Exception, new System.Text.RegularExpressions.Regex("ArgumentNullException: Value cannot be null")); entry.enabled = true;
            for (int i = 0; i < 120 && entry.InitializationError == null; i++) yield return null;
            Assert.That(entry.Ready, Is.False); Assert.That(entry.InitializationError, Is.Not.Null); Assert.That(Button("Save").interactable, Is.False);
            field.SetValue(entry, definition); Click("Load"); for (int i = 0; i < 300 && !entry.Ready; i++) yield return null;
            Assert.That(entry.Ready, Is.True); Assert.That(Button("Save").interactable, Is.True);
            entry.Session.Paused = true; double time = entry.Session.GameSeconds; entry.Camera.transform.position = new Vector3(-100, 999, -10); entry.GetComponent<WorldCameraInput>().Clamp(entry.Session.Map); yield return null;
            Assert.That(entry.Camera.transform.position.x, Is.GreaterThanOrEqualTo(entry.Camera.orthographicSize * entry.Camera.aspect)); Assert.That(entry.Camera.transform.position.y, Is.LessThanOrEqualTo(250 - entry.Camera.orthographicSize)); Assert.That(entry.Session.GameSeconds, Is.EqualTo(time));
        }
    }
}
#endif
