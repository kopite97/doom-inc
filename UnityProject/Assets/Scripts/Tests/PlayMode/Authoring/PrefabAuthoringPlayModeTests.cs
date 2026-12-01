#if UNITY_EDITOR
using System.Collections;
using DoomInc.Prototype;
using DoomInc.Prototype.Diagnostics;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace DoomInc.Tests
{
    public sealed class PrefabAuthoringPlayModeTests
    {
        private PrefabAuthoringPreview preview;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Diagnostics/Authoring/PrefabAuthoring.unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            preview = Object.FindFirstObjectByType<PrefabAuthoringPreview>();
            Assert.That(preview, Is.Not.Null);
        }

        [UnityTest]
        public IEnumerator InstancesAreIndependentAndReenableCreatesFreshState()
        {
            var a = preview.Creatures[0]; var b = preview.Creatures[1];
            var x = preview.Facilities[0]; var y = preview.Facilities[1];
            Assert.That(a.Definition, Is.SameAs(b.Definition));
            Assert.That(a.State, Is.Not.SameAs(b.State));
            a.State.ApplyDamage(11); x.State.ApplyDamage(19);
            Assert.That(a.State.CurrentHealth, Is.EqualTo(a.Definition.MaximumHealth - 11));
            Assert.That(b.State.CurrentHealth, Is.EqualTo(b.Definition.MaximumHealth));
            Assert.That(y.State.CurrentDurability, Is.EqualTo(y.Definition.MaximumDurability));
            preview.enabled = false;
            yield return null;
            Assert.That(a.State, Is.Null);
            Assert.That(a.SpeechBubbleAnchor.childCount, Is.Zero);
            preview.enabled = true;
            yield return null;
            Assert.That(a.State.CurrentHealth, Is.EqualTo(a.Definition.MaximumHealth));
            Assert.That(x.State.CurrentDurability, Is.EqualTo(x.Definition.MaximumDurability));
            Assert.That(a.SpeechBubbleAnchor.childCount, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator AnimationAdvancesPausesAndResumesWithoutChangingState()
        {
            var player = preview.Creatures[0].FramePlayer;
            int health = preview.Creatures[0].State.CurrentHealth;
            preview.SetMotion(SpriteMotion.Work);
            preview.SetPaused(true);
            int frozen = player.FrameIndex;
            player.Advance(.13f);
            Assert.That(player.FrameIndex, Is.EqualTo(frozen));
            player.SetPaused(false);
            player.Advance(.13f);
            Assert.That(player.FrameIndex, Is.EqualTo(1));
            Assert.That(player.TargetRenderer.sprite.name, Is.EqualTo("PrototypeSupport_Work_Down_02"));
            player.SetPaused(true);
            yield return new WaitForSecondsRealtime(.2f);
            Assert.That(player.FrameIndex, Is.EqualTo(1));
            player.SetPaused(false);
            yield return new WaitForSecondsRealtime(.16f);
            Assert.That(player.FrameIndex, Is.Not.EqualTo(1));
            Assert.That(preview.Creatures[0].State.CurrentHealth, Is.EqualTo(health));
        }

        [UnityTest]
        public IEnumerator BubbleAnchorAndUiVisibilityAreIndependentOfOtherCreature()
        {
            var a = preview.Creatures[0].SpeechBubbleAnchor;
            var b = preview.Creatures[1].SpeechBubbleAnchor;
            Vector3 bBefore = b.GetChild(0).position;
            Vector3 aBefore = a.GetChild(0).position;
            a.localPosition += Vector3.up * .5f;
            yield return null;
            Assert.That(a.GetChild(0).position.y, Is.EqualTo(aBefore.y + .5f).Within(.001f));
            Assert.That(b.GetChild(0).position, Is.EqualTo(bBefore));
            preview.SetUI(false);
            Assert.That(a.GetChild(0).gameObject.activeSelf, Is.False);
            preview.SetUI(true);
            Assert.That(b.GetChild(0).gameObject.activeSelf, Is.True);
            preview.SetScale(.75f);
            Assert.That(preview.Creatures[0].transform.localScale.x, Is.EqualTo(.75f));
            Assert.That(preview.Facilities[0].transform.localScale.x, Is.EqualTo(.75f));
        }
    }
}
#endif
