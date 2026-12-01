using System;
using System.IO;
using System.Linq;
using System.Reflection;
using DoomInc.Prototype.Diagnostics;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace DoomInc.Prototype.Editor
{
    public static class PrefabAuthoringSetup
    {
        private const string CaptureKey = "DoomInc.Plan045.CaptureSize";
        private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        public const string CreaturePath = "Assets/Prefabs/Creature/MintCreature.prefab";
        public const string FacilityPath = "Assets/Prefabs/Facility/CultivationFacility.prefab";
        public const string BubblePath = "Assets/Prefabs/UI/SpeechBubble/Temp_SpeechBubble.prefab";
        public const string ScenePath = "Assets/Scenes/Diagnostics/Authoring/PrefabAuthoring.unity";
        public const string CreatureBalancePath = "Assets/SO/Creature/MintCreatureBalance.asset";
        public const string FacilityBalancePath = "Assets/SO/Facility/CultivationFacilityBalance.asset";
        public const string CreatureAnimationPath = "Assets/SO/Presentation/Creature/MintCreatureAnimation.asset";
        public const string FacilityAnimationPath = "Assets/SO/Presentation/Facility/CultivationFacilityAnimation.asset";
        public const string CreatureSpritePath = "Assets/Sprites/Creature/PrototypeSupport/PrototypeSupport.png";
        public const string FacilitySpritePath = "Assets/Sprites/Facility/Cultivation/Cultivation.png";

        [MenuItem("Tools/Doom Inc/Authoring/Create Missing Sample Assets")]
        public static void CreateMissing()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play Mode first.");
            var creature = CreateDefinition<CreatureBalanceDefinition>(CreatureBalancePath, so =>
            {
                so.FindProperty("definitionId").stringValue = "mint-creature";
                so.FindProperty("holdingCost").intValue = 1;
                so.FindProperty("maximumHealth").intValue = 100;
            });
            var facility = CreateDefinition<FacilityBalanceDefinition>(FacilityBalancePath, so =>
            {
                so.FindProperty("definitionId").stringValue = "cultivation-facility";
                so.FindProperty("maximumDurability").intValue = 200;
            });
            creature.Validate(); facility.Validate();
            var creatureAnimation = CreateAnimation(CreatureAnimationPath, CreatureSpritePath, "PrototypeSupport_Idle_Down_", 4, .25f, "PrototypeSupport_Work_Down_", 6, .12f);
            var facilityAnimation = CreateAnimation(FacilityAnimationPath, FacilitySpritePath, "Cultivation_Idle_", 4, .25f, "Cultivation_Working_", 8, .15f);
            CreatePrefab(CreaturePath, creature, creatureAnimation, true);
            CreatePrefab(FacilityPath, facility, facilityAnimation, false);
            CreateBubble();
            CreateScene();
            AssetDatabase.SaveAssets();
            ValidateAssets();
            Debug.Log("PLAN-045 sample assets ready. Existing assets were not overwritten.");
        }

        [MenuItem("Tools/Doom Inc/Authoring/Open Preview Scene")]
        public static void OpenScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play Mode first.");
            for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCount; i++)
                if (UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty)
                    throw new InvalidOperationException("Save or discard current scene edits before opening the preview.");
            ValidateAssets();
            EditorSceneManager.OpenScene(ScenePath);
        }

        public static void ValidateAssets()
        {
            Require<GameObject>(CreaturePath).GetComponent<PrototypeCreatureView>().ValidateBindings();
            Require<GameObject>(FacilityPath).GetComponent<PrototypeFacilityView>().ValidateBindings();
            if (Require<GameObject>(BubblePath).GetComponent<Canvas>() == null)
                throw new InvalidOperationException("Bubble needs a world canvas.");
            Require<SceneAsset>(ScenePath);
        }

        // A reproducible Prefab Mode editing check. Restores each authored value even on failure.
        [MenuItem("Tools/Doom Inc/Authoring/Verify Prefab Editing")]
        public static void VerifyPrefabEditing()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play Mode first.");
            if (PrefabStageUtility.GetCurrentPrefabStage() != null)
                throw new InvalidOperationException("Close the current Prefab Mode stage first.");
            var stage = PrefabStageUtility.OpenPrefab(CreaturePath);
            var view = stage.prefabContentsRoot.GetComponent<PrototypeCreatureView>();
            Vector3 original = view.SpeechBubbleAnchor.localPosition;
            try
            {
                view.SpeechBubbleAnchor.localPosition = original + Vector3.up * .25f;
                PrefabUtility.SaveAsPrefabAsset(stage.prefabContentsRoot, CreaturePath);
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(Require<GameObject>(CreaturePath));
                try
                {
                    if (instance.GetComponent<PrototypeCreatureView>().SpeechBubbleAnchor.localPosition != original + Vector3.up * .25f)
                        throw new InvalidOperationException("Prefab child edit was not applied to the new instance.");
                }
                finally { UnityEngine.Object.DestroyImmediate(instance); }
            }
            finally
            {
                view.SpeechBubbleAnchor.localPosition = original;
                PrefabUtility.SaveAsPrefabAsset(stage.prefabContentsRoot, CreaturePath);
                StageUtility.GoToMainStage();
            }

            stage = PrefabStageUtility.OpenPrefab(BubblePath);
            var rect = (RectTransform)stage.prefabContentsRoot.transform;
            Vector2 size = rect.sizeDelta;
            try
            {
                rect.sizeDelta = size + new Vector2(12, 4);
                PrefabUtility.SaveAsPrefabAsset(stage.prefabContentsRoot, BubblePath);
                var a = (GameObject)PrefabUtility.InstantiatePrefab(Require<GameObject>(BubblePath));
                var b = (GameObject)PrefabUtility.InstantiatePrefab(Require<GameObject>(BubblePath));
                try
                {
                    if (((RectTransform)a.transform).sizeDelta != rect.sizeDelta || ((RectTransform)b.transform).sizeDelta != rect.sizeDelta)
                        throw new InvalidOperationException("Shared bubble layout edit was not applied to both instances.");
                }
                finally { UnityEngine.Object.DestroyImmediate(a); UnityEngine.Object.DestroyImmediate(b); }
            }
            finally
            {
                rect.sizeDelta = size;
                PrefabUtility.SaveAsPrefabAsset(stage.prefabContentsRoot, BubblePath);
                StageUtility.GoToMainStage();
            }
            ValidateAssets();
            Debug.Log("PLAN-045 Prefab Mode anchor and shared bubble layout edits verified and restored.");
        }

        public static object DescribeAssets()
        {
            ValidateAssets();
            string[] paths = { CreaturePath, FacilityPath, BubblePath, ScenePath, CreatureBalancePath, FacilityBalancePath, CreatureAnimationPath, FacilityAnimationPath };
            var creature = Require<GameObject>(CreaturePath).GetComponent<PrototypeCreatureView>();
            var facility = Require<GameObject>(FacilityPath).GetComponent<PrototypeFacilityView>();
            return new
            {
                assets = paths.Select(p => new { path = p, guid = AssetDatabase.AssetPathToGUID(p) }).ToArray(),
                developmentBalance = new { creature.Definition.DefinitionId, creature.Definition.MaximumHealth, creature.Definition.HoldingCost, facilityDurability = facility.Definition.MaximumDurability },
                sprites = new[] { creature.FramePlayer.AnimationSet, facility.FramePlayer.AnimationSet }.Select(a => new
                {
                    a.name, idleSeconds = a.FrameSeconds(SpriteMotion.Idle), workSeconds = a.FrameSeconds(SpriteMotion.Work),
                    idleCount = a.FrameCount(SpriteMotion.Idle), workCount = a.FrameCount(SpriteMotion.Work),
                    frames = new[] { SpriteMotion.Idle, SpriteMotion.Work }.SelectMany(m => Enumerable.Range(0, a.FrameCount(m)).Select(i =>
                    {
                        var s = a.Frame(m, i);
                        return new { s.name, s.pixelsPerUnit, rect = s.rect.ToString(), pivot = s.pivot.ToString(), path = AssetDatabase.GetAssetPath(s) };
                    })).ToArray()
                }).ToArray(),
                creatureVisualScale = creature.FramePlayer.TargetRenderer.transform.localScale.ToString(),
                facilityVisualScale = facility.FramePlayer.TargetRenderer.transform.localScale.ToString(),
                anchor = creature.SpeechBubbleAnchor.localPosition.ToString(),
                bubbleSize = ((RectTransform)Require<GameObject>(BubblePath).transform).sizeDelta.ToString(),
                buildSceneIncluded = EditorBuildSettings.scenes.Any(s => s.path == ScenePath)
            };
        }

        public static object DescribePreview()
        {
            var preview = UnityEngine.Object.FindFirstObjectByType<PrefabAuthoringPreview>();
            if (preview == null) throw new InvalidOperationException("Open the preview and enter Play Mode first.");
            return new
            {
                frame = Time.frameCount, realtime = Time.realtimeSinceStartup, preview.ShowUI, preview.DisplayScale,
                screen = new { Screen.width, Screen.height },
                camera = new { Camera.main.orthographicSize, position = Camera.main.transform.position.ToString() },
                creatures = preview.Creatures.Select(v => new { health = v.State.CurrentHealth, v.FramePlayer.FrameIndex, v.FramePlayer.Paused, motion = v.FramePlayer.Motion.ToString(), sprite = v.FramePlayer.TargetRenderer.sprite.name, bounds = v.FramePlayer.TargetRenderer.bounds.size.ToString(), bubbles = v.SpeechBubbleAnchor.childCount }).ToArray(),
                facilities = preview.Facilities.Select(v => new { durability = v.State.CurrentDurability, v.FramePlayer.FrameIndex, sprite = v.FramePlayer.TargetRenderer.sprite.name, bounds = v.FramePlayer.TargetRenderer.bounds.size.ToString() }).ToArray()
            };
        }

        // Editor-only compatibility adapter for the installed 6000.3 Game View API.
        // Store restoration metadata in SessionState so recompilation does not lose it.
        public static void SetCaptureSize(int width, int height)
        {
            if ((width != 1280 || height != 720) && (width != 1920 || height != 1080))
                throw new ArgumentOutOfRangeException(nameof(width));
            var assembly = typeof(UnityEditor.Editor).Assembly;
            var viewType = assembly.GetType("UnityEditor.GameView", true);
            var view = EditorWindow.GetWindow(viewType);
            var selected = viewType.GetProperty("selectedSizeIndex", InstanceFlags);
            var sizesType = assembly.GetType("UnityEditor.GameViewSizes", true);
            var singleton = typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
            var sizes = singleton.GetProperty("instance").GetValue(null);
            var group = sizesType.GetProperty("currentGroup", InstanceFlags).GetValue(sizes);
            var groupType = group.GetType();
            if (SessionState.GetInt(CaptureKey, -1) < 0)
            {
                SessionState.SetInt(CaptureKey, (int)selected.GetValue(view));
                SessionState.SetInt(CaptureKey + ".count", (int)groupType.GetMethod("GetTotalCount").Invoke(group, null));
            }
            var labels = (string[])groupType.GetMethod("GetDisplayTexts").Invoke(group, null);
            string label = "PLAN045_" + width + "x" + height;
            int index = Array.FindIndex(labels, text => text.Contains(label));
            if (index < 0)
            {
                var sizeType = assembly.GetType("UnityEditor.GameViewSize", true);
                var kindType = assembly.GetType("UnityEditor.GameViewSizeType", true);
                var size = Activator.CreateInstance(sizeType, Enum.Parse(kindType, "FixedResolution"), width, height, label);
                index = labels.Length;
                groupType.GetMethod("AddCustomSize").Invoke(group, new[] { size });
            }
            selected.SetValue(view, index);
            view.Repaint();
        }

        public static object RestoreCaptureSize()
        {
            int original = SessionState.GetInt(CaptureKey, -1);
            if (original < 0) return "No capture size override";
            var assembly = typeof(UnityEditor.Editor).Assembly;
            var viewType = assembly.GetType("UnityEditor.GameView", true);
            var view = EditorWindow.GetWindow(viewType);
            var sizesType = assembly.GetType("UnityEditor.GameViewSizes", true);
            var sizes = typeof(ScriptableSingleton<>).MakeGenericType(sizesType).GetProperty("instance").GetValue(null);
            var group = sizesType.GetProperty("currentGroup", InstanceFlags).GetValue(sizes);
            var labels = (string[])group.GetType().GetMethod("GetDisplayTexts").Invoke(group, null);
            viewType.GetProperty("selectedSizeIndex", InstanceFlags).SetValue(view, original);
            for (int i = labels.Length - 1; i >= SessionState.GetInt(CaptureKey + ".count", labels.Length); i--)
                if (labels[i].Contains("PLAN045_")) group.GetType().GetMethod("RemoveCustomSize").Invoke(group, new object[] { i });
            SessionState.EraseInt(CaptureKey); SessionState.EraseInt(CaptureKey + ".count");
            view.Repaint();
            return new { selectedSizeIndex = original, remainingSizes = group.GetType().GetMethod("GetTotalCount").Invoke(group, null) };
        }

        public static void Capture(string name)
        {
            if (!EditorApplication.isPlaying) throw new InvalidOperationException("Capture requires Play Mode.");
            if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || Path.GetFileName(name) != name || !name.EndsWith(".png", StringComparison.Ordinal))
                throw new ArgumentException("Use a PNG file name without directories.", nameof(name));
            string path = Path.GetFullPath(Path.Combine(Application.dataPath, "../../docs/plans/evidence/PLAN-045/run-001", name));
            if (File.Exists(path)) throw new IOException("Evidence already exists: " + path);
            ScreenCapture.CaptureScreenshot(path);
        }

        private static T Require<T>(string path) where T : UnityEngine.Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null) throw new InvalidOperationException("Missing or wrong asset type: " + path);
            return asset;
        }

        private static bool Exists(string path) => File.Exists(path);
        private static void Folder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder)) return;
            string parent = Path.GetDirectoryName(folder).Replace('\\', '/');
            Folder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }

        private static T CreateDefinition<T>(string path, Action<SerializedObject> configure) where T : ScriptableObject
        {
            if (Exists(path)) return Require<T>(path);
            Folder(Path.GetDirectoryName(path).Replace('\\', '/'));
            var asset = ScriptableObject.CreateInstance<T>();
            var so = new SerializedObject(asset);
            configure(so);
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static SpriteAnimationSet CreateAnimation(string path, string spritePath, string idle, int idleCount, float idleSeconds, string work, int workCount, float workSeconds)
        {
            var sprites = AssetDatabase.LoadAllAssetsAtPath(spritePath).OfType<Sprite>().ToDictionary(s => s.name);
            var result = CreateDefinition<SpriteAnimationSet>(path, so =>
            {
                SetFrames(so.FindProperty("idleFrames"), sprites, idle, idleCount);
                SetFrames(so.FindProperty("workFrames"), sprites, work, workCount);
                so.FindProperty("idleFrameSeconds").floatValue = idleSeconds;
                so.FindProperty("workFrameSeconds").floatValue = workSeconds;
            });
            result.Validate();
            return result;
        }

        private static void SetFrames(SerializedProperty property, System.Collections.Generic.Dictionary<string, Sprite> sprites, string prefix, int count)
        {
            property.arraySize = count;
            for (int i = 0; i < count; i++) property.GetArrayElementAtIndex(i).objectReferenceValue = sprites[prefix + (i + 1).ToString("00")];
        }

        public static void SetReference(UnityEngine.Object target, string field, UnityEngine.Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreatePrefab(string path, ScriptableObject definition, SpriteAnimationSet animation, bool creature)
        {
            if (Exists(path)) { Require<GameObject>(path); return; }
            Folder(Path.GetDirectoryName(path).Replace('\\', '/'));
            var root = new GameObject(Path.GetFileNameWithoutExtension(path));
            root.SetActive(false);
            try
            {
                var visual = new GameObject("Visual");
                visual.transform.SetParent(root.transform, false);
                visual.transform.localScale = Vector3.one * .5f;
                var renderer = visual.AddComponent<SpriteRenderer>();
                renderer.sprite = animation.Frame(SpriteMotion.Idle, 0);
                renderer.sortingOrder = creature ? 3 : 2;
                var player = root.AddComponent<SpriteFramePlayer>();
                SetReference(player, "animationSet", animation);
                SetReference(player, "targetRenderer", renderer);
                if (creature)
                {
                    var anchor = new GameObject("SpeechBubbleAnchor").transform;
                    anchor.SetParent(root.transform, false);
                    anchor.localPosition = new Vector3(0, .8f, 0);
                    var view = root.AddComponent<PrototypeCreatureView>();
                    SetReference(view, "definition", definition);
                    SetReference(view, "framePlayer", player);
                    SetReference(view, "speechBubbleAnchor", anchor);
                }
                else
                {
                    var view = root.AddComponent<PrototypeFacilityView>();
                    SetReference(view, "definition", definition);
                    SetReference(view, "framePlayer", player);
                }
                root.SetActive(true);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }

        private static void CreateBubble()
        {
            if (Exists(BubblePath)) { Require<GameObject>(BubblePath); return; }
            Folder(Path.GetDirectoryName(BubblePath).Replace('\\', '/'));
            var root = new GameObject("Temp_SpeechBubble", typeof(RectTransform), typeof(Canvas));
            try
            {
                var canvas = root.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.WorldSpace;
                canvas.sortingOrder = 10;
                var rect = (RectTransform)root.transform;
                rect.sizeDelta = new Vector2(100, 36);
                rect.localScale = Vector3.one * .01f;
                var background = new GameObject("Temp_Background", typeof(RectTransform), typeof(Image));
                background.transform.SetParent(root.transform, false);
                Stretch((RectTransform)background.transform);
                background.GetComponent<Image>().color = new Color(.94f, .96f, .9f);
                var text = new GameObject("Temp_Text", typeof(RectTransform), typeof(Text));
                text.transform.SetParent(root.transform, false);
                Stretch((RectTransform)text.transform);
                var label = text.GetComponent<Text>();
                label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                label.fontSize = 24;
                label.alignment = TextAnchor.MiddleCenter;
                label.color = new Color(.1f, .16f, .12f);
                label.text = "...";
                PrefabUtility.SaveAsPrefabAsset(root, BubblePath);
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        }

        private static void CreateScene()
        {
            if (Exists(ScenePath)) { Require<SceneAsset>(ScenePath); return; }
            Folder(Path.GetDirectoryName(ScenePath).Replace('\\', '/'));
            var previous = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            try
            {
                UnityEngine.SceneManagement.SceneManager.SetActiveScene(scene);
                var camera = new GameObject("AuthoringCamera", typeof(Camera)).GetComponent<Camera>();
                camera.tag = "MainCamera";
                camera.transform.position = new Vector3(0, 0, -10);
                camera.orthographic = true; camera.orthographicSize = 5;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.16f, .22f, .18f);
                var root = new GameObject("AuthoringPreview");
                var preview = root.AddComponent<PrefabAuthoringPreview>();
                var so = new SerializedObject(preview);
                var creatures = so.FindProperty("creatures"); creatures.arraySize = 2;
                var facilities = so.FindProperty("facilities"); facilities.arraySize = 2;
                for (int i = 0; i < 2; i++)
                {
                    var creature = (GameObject)PrefabUtility.InstantiatePrefab(Require<GameObject>(CreaturePath), scene);
                    creature.name = "MintCreature_" + (i == 0 ? "A" : "B");
                    creature.transform.position = new Vector3(-2 + i * 2, -1, 0);
                    creatures.GetArrayElementAtIndex(i).objectReferenceValue = creature.GetComponent<PrototypeCreatureView>();
                    var facility = (GameObject)PrefabUtility.InstantiatePrefab(Require<GameObject>(FacilityPath), scene);
                    facility.name = "CultivationFacility_" + (i == 0 ? "A" : "B");
                    facility.transform.position = new Vector3(2 + i * 3, 1, 0);
                    facilities.GetArrayElementAtIndex(i).objectReferenceValue = facility.GetComponent<PrototypeFacilityView>();
                }
                so.FindProperty("speechBubblePrefab").objectReferenceValue = Require<GameObject>(BubblePath);
                so.ApplyModifiedPropertiesWithoutUndo();
                // Reuse a built-in white UI sprite only for diagnostic geometry; no new art.
                Sprite white = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
                for (int x = -5; x <= 7; x++) Guide("GridColumn", white, new Vector3(x, 0, 1), new Vector2(.015f, 7), new Color(.3f, .37f, .3f));
                for (int y = -3; y <= 4; y++) Guide("GridRow", white, new Vector3(1, y, 1), new Vector2(12, .015f), new Color(.3f, .37f, .3f));
                Guide("Temp_HumanScaleBody", white, new Vector3(-4, -.25f, 0), new Vector2(.5f, 1.25f), new Color(.65f, .68f, .6f));
                Guide("Temp_HumanScaleHead", white, new Vector3(-4, .625f, 0), new Vector2(.4f, .5f), new Color(.65f, .68f, .6f));
                EditorSceneManager.SaveScene(scene, ScenePath);
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
                if (previous.IsValid()) UnityEngine.SceneManagement.SceneManager.SetActiveScene(previous);
            }
        }

        private static void Guide(string name, Sprite sprite, Vector3 position, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(SpriteRenderer));
            go.transform.position = position;
            var renderer = go.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite; renderer.color = color; renderer.sortingOrder = -1;
            go.transform.localScale = new Vector3(size.x / sprite.bounds.size.x, size.y / sprite.bounds.size.y, 1);
        }
    }
}
