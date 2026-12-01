using System;
using UnityEngine;

namespace DoomInc.Prototype.Diagnostics
{
    // A small authoring harness. Owns sample state, not production/session rules.
    [DefaultExecutionOrder(100)]
    public sealed class PrefabAuthoringPreview : MonoBehaviour
    {
        [SerializeField] private PrototypeCreatureView[] creatures;
        [SerializeField] private PrototypeFacilityView[] facilities;
        [SerializeField] private GameObject speechBubblePrefab;
        private GameObject[] bubbles;
        public PrototypeCreatureView[] Creatures => creatures;
        public PrototypeFacilityView[] Facilities => facilities;
        public bool ShowUI { get; private set; } = true;
        public float DisplayScale { get; private set; } = 1;

        private void OnEnable()
        {
            if (creatures == null || creatures.Length != 2 || facilities == null || facilities.Length != 2 || speechBubblePrefab == null)
                throw new InvalidOperationException("Authoring preview requires two creatures, two facilities and a bubble prefab.");
            bubbles = new GameObject[creatures.Length];
            for (int i = 0; i < creatures.Length; i++)
            {
                creatures[i].Bind(new CreatureRuntimeState(creatures[i].Definition));
                bubbles[i] = Instantiate(speechBubblePrefab, creatures[i].SpeechBubbleAnchor, false);
            }
            foreach (var facility in facilities) facility.Bind(new FacilityRuntimeState(facility.Definition));
            SetScale(1);
            SetUI(true);
            SetMotion(SpriteMotion.Idle);
            SetPaused(true);
        }

        private void OnDisable()
        {
            if (bubbles != null)
                foreach (var bubble in bubbles) if (bubble != null) Destroy(bubble);
            bubbles = null;
            if (creatures != null) foreach (var creature in creatures) if (creature != null) creature.Unbind();
            if (facilities != null) foreach (var facility in facilities) if (facility != null) facility.Unbind();
        }

        public void SetMotion(SpriteMotion motion)
        {
            foreach (var creature in creatures) creature.FramePlayer.Play(motion);
            foreach (var facility in facilities) facility.FramePlayer.Play(motion);
        }

        public void SetPaused(bool paused)
        {
            foreach (var creature in creatures) creature.FramePlayer.SetPaused(paused);
            foreach (var facility in facilities) facility.FramePlayer.SetPaused(paused);
        }

        public void SetUI(bool visible)
        {
            ShowUI = visible;
            if (bubbles != null) foreach (var bubble in bubbles) if (bubble != null) bubble.SetActive(visible);
        }

        public void SetScale(float scale)
        {
            if (scale != 1 && scale != 0.75f) throw new ArgumentOutOfRangeException(nameof(scale));
            DisplayScale = scale;
            foreach (var creature in creatures) creature.transform.localScale = Vector3.one * scale;
            foreach (var facility in facilities) facility.transform.localScale = Vector3.one * scale;
        }

        private void Update()
        {
            if (creatures != null) foreach (var creature in creatures) if (creature != null && creature.isActiveAndEnabled) creature.FramePlayer.Advance(Time.unscaledDeltaTime);
            if (facilities != null) foreach (var facility in facilities) if (facility != null && facility.isActiveAndEnabled) facility.FramePlayer.Advance(Time.unscaledDeltaTime);
        }

        private void OnGUI()
        {
            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.H)
            {
                SetUI(!ShowUI);
                Event.current.Use();
            }
            if (!ShowUI) return;
            GUILayout.BeginArea(new Rect(16, 16, 245, 355), GUI.skin.box);
            GUILayout.Label("DOOM INC / AUTHORING");
            GUILayout.Label("PLAN-045 / sample values only");
            GUILayout.Space(10);
            if (GUILayout.Button("Static")) { SetMotion(SpriteMotion.Idle); SetPaused(true); }
            if (GUILayout.Button("Idle")) SetMotion(SpriteMotion.Idle);
            if (GUILayout.Button("Work (visual only)")) SetMotion(SpriteMotion.Work);
            if (GUILayout.Button("Pause / Resume")) SetPaused(!creatures[0].FramePlayer.Paused);
            if (GUILayout.Button("Scale A 1.00 / B 0.75")) SetScale(DisplayScale == 1 ? 0.75f : 1);
            if (GUILayout.Button("Hide UI (H to restore)")) SetUI(false);
            GUILayout.Label($"Display scale: {DisplayScale:0.00} / PPU 32");
            GUILayout.Label("Grid: 1 unit / human guide: 1.75");
            GUILayout.Label($"Creature A/B: {creatures[0].State?.CurrentHealth} / {creatures[1].State?.CurrentHealth}");
            GUILayout.Label($"Facility A/B: {facilities[0].State?.CurrentDurability} / {facilities[1].State?.CurrentDurability}");
            GUILayout.Label("No production, map or save IO");
            GUILayout.EndArea();
        }
    }
}
