using System;
using System.IO;
using System.Linq;
using DoomInc.Prototype.Diagnostics;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
namespace DoomInc.Prototype.Editor
{
    public static class WorldFoundationSetup
    {
        public const string DiagnosticScene = "Assets/Scenes/Diagnostics/World/WorldFoundation.unity";
        public const string LaboratoryScene = "Assets/Scenes/Gameplay/Laboratory/PrototypeLaboratory.unity";
        public const string BootstrapScene = "Assets/Scenes/Gameplay/Bootstrap/PrototypeBootstrap.unity";
        private const string WorldRoot = "Assets/SO/World/";
        private static readonly Color Panel = new Color(.055f, .09f, .11f, .96f), Accent = new Color(.22f, .59f, .48f), TextColor = new Color(.94f, .97f, .93f);
        private static TMP_FontAsset Font => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/Mulmaru/MulmaruDynamic.asset");
        [MenuItem("Tools/Doom Inc/World/Create Missing Foundation Assets")]
        public static void CreateMissing()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetActiveScene().isDirty) throw new InvalidOperationException("Stop Play and save the current scene first.");
            string original = SceneManager.GetActiveScene().path;
            try
            {
                var grass = Tile("Grass", new Color(.18f, .31f, .23f)); var bare = Tile("BareGround", new Color(.35f, .36f, .24f));
                var naturals = new[] { Natural("ForestTree", "forest-tree", "Tree", new Color(.19f, .43f, .29f)), Natural("StoneDeposit", "stone-deposit", "Stone", new Color(.57f, .63f, .60f)), Natural("StarterBiomass", "starter-biomass", "Biomass", new Color(.62f, .75f, .30f)) };
                var map = Definition<PrototypeMapDefinition>(WorldRoot + "ForestPlainMap.asset", so =>
                {
                    var placements = new System.Collections.Generic.List<NaturalPlacement>();
                    // Deterministic authoring fixture: central clearing, nearby starter biomass and distant groves.
                    placements.Add(new NaturalPlacement { definitionId = "starter-biomass", x = 131, y = 126 });
                    placements.Add(new NaturalPlacement { definitionId = "stone-deposit", x = 116, y = 132 });
                    for (int y = 8; y < 245; y += 11) for (int x = 8; x < 245; x += 13)
                    {
                        int px = x + (y % 5), py = y + (x % 3);
                        if (Math.Abs(px - 125) < 13 && Math.Abs(py - 125) < 11) continue;
                        placements.Add(new NaturalPlacement { definitionId = (x + y) % 7 == 0 ? "stone-deposit" : "forest-tree", x = px, y = py });
                    }
                    var p = so.FindProperty("placements"); p.arraySize = placements.Count;
                    for (int i = 0; i < placements.Count; i++) { var v = p.GetArrayElementAtIndex(i); v.FindPropertyRelative("definitionId").stringValue = placements[i].definitionId; v.FindPropertyRelative("x").intValue = placements[i].x; v.FindPropertyRelative("y").intValue = placements[i].y; }
                });
                var natural = NaturalPrefab(); var recovery = RecoveryPrefab(); var hud = HudPrefab(recovery);
                CreateScene(LaboratoryScene, false, map, naturals, grass, bare, natural, hud);
                CreateScene(DiagnosticScene, true, map, naturals, grass, bare, natural, hud);
                RepairSceneBindings(LaboratoryScene); RepairSceneBindings(DiagnosticScene);
                if (!File.Exists(BootstrapScene)) { var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); new GameObject("PrototypeBootstrap").AddComponent<PrototypeBootstrap>(); Folder(Path.GetDirectoryName(BootstrapScene).Replace('\\', '/')); EditorSceneManager.SaveScene(s, BootstrapScene); }
            }
            finally { if (!string.IsNullOrEmpty(original)) EditorSceneManager.OpenScene(original); }
        }
        private static void CreateScene(string path, bool diagnostic, PrototypeMapDefinition map, NaturalObjectDefinition[] naturals, Tile grass, Tile bare, NaturalObjectView natural, WorldHudView hudPrefab)
        {
            if (File.Exists(path)) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("PrototypeWorld"); var entry = root.AddComponent<PrototypeLaboratoryEntry>();
            var driver = root.AddComponent<WorldUpdateDriver>(); Set(driver, "entry", entry);
            var camera = new GameObject("WorldCamera").AddComponent<Camera>(); camera.orthographic = true; camera.orthographicSize = 12; camera.transform.position = new Vector3(125, 125, -10); camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Panel; camera.tag = "MainCamera";
            var cameraInput = root.AddComponent<WorldCameraInput>(); Set(cameraInput, "worldCamera", camera);
            var selectionInput = root.AddComponent<WorldSelectionInput>();
            var grid = new GameObject("GroundGrid", typeof(Grid)); var ground = new GameObject("Ground", typeof(Tilemap), typeof(TilemapRenderer)); ground.transform.SetParent(grid.transform, false); ground.GetComponent<TilemapRenderer>().sortingOrder = -100;
            var mapView = grid.AddComponent<PrototypeMapView>(); Set(mapView, "ground", ground.GetComponent<Tilemap>()); Set(mapView, "grass", grass); Set(mapView, "bare", bare);
            var selection = new GameObject("Selection").AddComponent<WorldSelectionView>(); var line = selection.gameObject.AddComponent<LineRenderer>(); line.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat"); line.startColor = line.endColor = new Color(.75f, 1, .65f); line.startWidth = line.endWidth = .06f; line.sortingOrder = 100; line.enabled = false; Set(selection, "outline", line);
            var hud = ((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/World/Temp_WorldHud.prefab"))).GetComponent<WorldHudView>(); var events = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule)); events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            var entities = new GameObject("EntityViews").transform;
            Set(entry, "mapDefinition", map); Set(entry, "naturalDefinitions", naturals); Set(entry, "creaturePrefab", AssetDatabase.LoadAssetAtPath<GameObject>(PrefabAuthoringSetup.CreaturePath).GetComponent<PrototypeCreatureView>()); Set(entry, "facilityPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(PrefabAuthoringSetup.FacilityPath).GetComponent<PrototypeFacilityView>());
            Set(entry, "naturalPrefab", natural); Set(entry, "mapView", mapView); Set(entry, "cameraInput", cameraInput); Set(entry, "selectionInput", selectionInput); Set(entry, "selectionView", selection); Set(entry, "hud", hud); Set(entry, "entityRoot", entities);
            if (diagnostic) Set(root.AddComponent<WorldFoundationPreview>(), "entry", entry);
            Folder(Path.GetDirectoryName(path).Replace('\\', '/')); EditorSceneManager.SaveScene(scene, path);
        }
        private static NaturalObjectDefinition Natural(string file, string id, string sprite, Color color)
        { var image = Sprite(sprite, color); return Definition<NaturalObjectDefinition>(WorldRoot + file + ".asset", so => { so.FindProperty("definitionId").stringValue = id; so.FindProperty("sprite").objectReferenceValue = image; }); }
        private static Tile Tile(string name, Color color)
        {
            var sprite = Sprite(name, color); string path = WorldRoot + "Tiles/Temp_" + name + "Tile.asset";
            var tile = AssetDatabase.LoadAssetAtPath<Tile>(path); if (tile != null) return tile;
            tile = ScriptableObject.CreateInstance<Tile>(); tile.sprite = sprite; tile.colliderType = UnityEngine.Tilemaps.Tile.ColliderType.None; Folder(WorldRoot + "Tiles"); AssetDatabase.CreateAsset(tile, path); return tile;
        }
        private static Sprite Sprite(string name, Color color)
        {
            string path = "Assets/Sprites/World/Prototype/Temp_" + name + ".png";
            if (!File.Exists(path))
            {
                Folder("Assets/Sprites/World/Prototype"); var texture = new Texture2D(16, 16, TextureFormat.RGBA32, false); bool tile = name == "Grass" || name == "BareGround";
                for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++)
                {
                    bool filled = tile || (name == "Tree" ? (y < 5 ? x >= 6 && x <= 9 : Math.Abs(x - 7.5f) < (16 - y) * .7f + 2) : ((x - 7.5f) * (x - 7.5f) / 49 + (y - 7.5f) * (y - 7.5f) / 25 < 1));
                    var pixel = color * (((x * 7 + y * 11) % 17 == 0) ? 1.12f : 1); pixel.a = filled ? 1 : 0; texture.SetPixel(x, y, pixel);
                }
                texture.Apply(); File.WriteAllBytes(path, texture.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(texture); AssetDatabase.ImportAsset(path);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path); importer.textureType = TextureImporterType.Sprite; importer.spritePixelsPerUnit = 16; importer.filterMode = FilterMode.Point; importer.mipmapEnabled = false; importer.textureCompression = TextureImporterCompression.Uncompressed; importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        private static NaturalObjectView NaturalPrefab()
        {
            const string path = "Assets/Prefabs/World/NaturalObject/Temp_NaturalObject.prefab"; var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (existing != null) return existing.GetComponent<NaturalObjectView>();
            var go = new GameObject("Temp_NaturalObject"); var renderer = go.AddComponent<SpriteRenderer>(); renderer.sortingOrder = 1; var view = go.AddComponent<NaturalObjectView>(); Set(view, "target", renderer); return SavePrefab(go, path).GetComponent<NaturalObjectView>();
        }
        private static SaveRecoveryView RecoveryPrefab()
        {
            const string path = "Assets/Prefabs/UI/World/Temp_SaveRecovery.prefab"; var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (existing != null) return existing.GetComponent<SaveRecoveryView>();
            var root = Box("Temp_SaveRecovery", null, Vector2.zero, new Vector2(1920, 1080), new Color(0, 0, 0, .65f)); var rt = root.GetComponent<RectTransform>(); rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero;
            var panel = Box("Dialog", root.transform, Vector2.zero, new Vector2(720, 360), Panel);
            var view = root.AddComponent<SaveRecoveryView>(); Set(view, "message", Label("Message", panel.transform, new Vector2(0, 45), new Vector2(640, 200), 26)); Set(view, "confirm", Button("Confirm", panel.transform, new Vector2(-160, -130), new Vector2(260, 52))); Set(view, "cancel", Button("Cancel", panel.transform, new Vector2(160, -130), new Vector2(260, 52)));
            root.SetActive(false); return SavePrefab(root, path).GetComponent<SaveRecoveryView>();
        }
        private static WorldHudView HudPrefab(SaveRecoveryView recoveryPrefab)
        {
            const string path = "Assets/Prefabs/UI/World/Temp_WorldHud.prefab"; var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (existing != null) return existing.GetComponent<WorldHudView>();
            var root = new GameObject("Temp_WorldHud", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)); root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920, 1080); scaler.matchWidthOrHeight = .5f;
            var view = root.AddComponent<WorldHudView>();
            var top = Box("Header", root.transform, new Vector2(0, -68), new Vector2(1840, 88), Panel); Anchor(top, new Vector2(.5f, 1));
            Set(view, "title", Label("Title", top.transform, new Vector2(-640, 0), new Vector2(460, 56), 34));
            Set(view, "clock", Label("Clock", top.transform, new Vector2(-150, 0), new Vector2(450, 56), 26));
            Set(view, "pause", Button("Pause", top.transform, new Vector2(370, 0), new Vector2(170, 52))); Set(view, "save", Button("Save", top.transform, new Vector2(560, 0), new Vector2(170, 52))); Set(view, "load", Button("Load", top.transform, new Vector2(750, 0), new Vector2(170, 52)));
            var info = Box("SelectionPanel", root.transform, new Vector2(-280, -236), new Vector2(480, 200), Panel); Anchor(info, Vector2.one); Set(view, "selection", Label("SelectionText", info.transform, Vector2.zero, new Vector2(432, 160), 26));
            var bottom = Box("Footer", root.transform, new Vector2(0, 76), new Vector2(1240, 104), Panel); Anchor(bottom, new Vector2(.5f, 0));
            Set(view, "instructions", Label("Instructions", bottom.transform, new Vector2(0, 23), new Vector2(1180, 42), 24)); Set(view, "notification", Label("Notification", bottom.transform, new Vector2(0, -25), new Vector2(1180, 42), 24));
            var recovery = ((GameObject)PrefabUtility.InstantiatePrefab(recoveryPrefab.gameObject, root.transform)).GetComponent<SaveRecoveryView>(); Set(view, "recovery", recovery); return SavePrefab(root, path).GetComponent<WorldHudView>();
        }
        private static void RepairSceneBindings(string path)
        {
            var scene = EditorSceneManager.OpenScene(path); var entry = UnityEngine.Object.FindFirstObjectByType<PrototypeLaboratoryEntry>();
            var hud = UnityEngine.Object.FindFirstObjectByType<WorldHudView>();
            if (hud == null) hud = ((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/World/Temp_WorldHud.prefab"))).GetComponent<WorldHudView>();
            SetMissing(entry, "hud", hud); SetMissing(entry, "naturalPrefab", AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/World/NaturalObject/Temp_NaturalObject.prefab").GetComponent<NaturalObjectView>());
            SetMissing(entry, "mapDefinition", AssetDatabase.LoadAssetAtPath<PrototypeMapDefinition>(WorldRoot + "ForestPlainMap.asset"));
            var so = new SerializedObject(entry); var definitions = so.FindProperty("naturalDefinitions");
            if (definitions.arraySize == 0 || Enumerable.Range(0, definitions.arraySize).Any(i => definitions.GetArrayElementAtIndex(i).objectReferenceValue == null))
                Set(entry, "naturalDefinitions", new UnityEngine.Object[] { AssetDatabase.LoadAssetAtPath<NaturalObjectDefinition>(WorldRoot + "ForestTree.asset"), AssetDatabase.LoadAssetAtPath<NaturalObjectDefinition>(WorldRoot + "StoneDeposit.asset"), AssetDatabase.LoadAssetAtPath<NaturalObjectDefinition>(WorldRoot + "StarterBiomass.asset") });
            var mapView = UnityEngine.Object.FindFirstObjectByType<PrototypeMapView>();
            SetMissing(mapView, "grass", AssetDatabase.LoadAssetAtPath<Tile>(WorldRoot + "Tiles/Temp_GrassTile.asset")); SetMissing(mapView, "bare", AssetDatabase.LoadAssetAtPath<Tile>(WorldRoot + "Tiles/Temp_BareGroundTile.asset"));
            EditorSceneManager.SaveScene(scene);
        }
        public static object ObserveSpatialCosts()
        {
            var catalog = new PrototypeDefinitionCatalog(AssetDatabase.LoadAssetAtPath<PrototypeMapDefinition>(WorldRoot + "ForestPlainMap.asset"), new[] { AssetDatabase.LoadAssetAtPath<CreatureBalanceDefinition>(PrefabAuthoringSetup.CreatureBalancePath) }, new[] { AssetDatabase.LoadAssetAtPath<FacilityBalanceDefinition>(PrefabAuthoringSetup.FacilityBalancePath) }, new[] { AssetDatabase.LoadAssetAtPath<NaturalObjectDefinition>(WorldRoot + "ForestTree.asset"), AssetDatabase.LoadAssetAtPath<NaturalObjectDefinition>(WorldRoot + "StoneDeposit.asset"), AssetDatabase.LoadAssetAtPath<NaturalObjectDefinition>(WorldRoot + "StarterBiomass.asset") });
            using (var session = PrototypeSessionFactory.Create(catalog, 1))
            {
                long a = session.AddCreature("mint-creature", new MapCell(125, 125)); session.AddCreature("mint-creature", new MapCell(127, 126)); session.AddFacility("cultivation-facility", new RectInt(120, 123, 2, 2));
                var update = new WorldUpdateManager(session); update.Tick(0); session.Creatures.RequestMove(a, new MapCell(113, 124));
                var frames = new System.Collections.Generic.List<object>(); var result = new System.Collections.Generic.List<long>();
                for (int frame = 0; frame < 120; frame++)
                {
                    long allocation = GC.GetAllocatedBytesForCurrentThread(), start = System.Diagnostics.Stopwatch.GetTimestamp();
                    update.Tick(1.0 / 60); double milliseconds = (System.Diagnostics.Stopwatch.GetTimestamp() - start) * 1000.0 / System.Diagnostics.Stopwatch.Frequency; long bytes = GC.GetAllocatedBytesForCurrentThread() - allocation;
                    frames.Add(new { frame, work = session.Paths.LastWork, milliseconds, allocatedBytes = bytes, activeCreatures = session.Creatures.ActiveCount });
                }
                session.Map.Index.QueryCircle(new Vector2(125, 125), 12, result); int candidates = session.Map.Index.LastCandidateCount, matches = result.Count;
                var admission = new PathRequestManager(session.Map, 2); var ordinary = admission.Submit(a, 1, new MapCell(125, 125), new MapCell(113, 124), false); int admittedFrame = -1;
                for (int frame = 1; frame <= 20; frame++) { admission.Tick(1.0 / 60); if (admittedFrame < 0 && admission.LastWork > 0) admittedFrame = frame; }
                return new { unity = Application.unityVersion, cpu = SystemInfo.processorType, map = new { width = session.Map.Width, height = session.Map.Height }, naturalCount = session.Naturals.Count(), creatureCount = session.Creatures.Count, facilityCount = session.Facilities.Count, bucketSize = 8, admissionSeconds = .2, frameBudget = 256, parallelSearches = 2, quantum = 32, ordinaryAdmissionFrame = admittedFrame, ordinaryWaitSeconds = admittedFrame / 60.0, queryCandidates = candidates, queryMatches = matches, totalRequests = session.Paths.TotalRequests, centralTicks = update.TickCount, frames, scope = "120 ordinary fixed-step logical ticks in Editor; excludes rendering, save IO and stress workloads; not a frame-time guarantee" };
            }
        }
        public static void UpdateRecoveryLayout()
        {
            const string path = "Assets/Prefabs/UI/World/Temp_SaveRecovery.prefab"; var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var panel = (RectTransform)root.transform.Find("Dialog"); panel.sizeDelta = new Vector2(720, 360);
                var message = (RectTransform)panel.Find("Message"); message.sizeDelta = new Vector2(640, 200); message.anchoredPosition = new Vector2(0, 45);
                ((RectTransform)panel.Find("Confirm")).anchoredPosition = new Vector2(-160, -130); ((RectTransform)panel.Find("Cancel")).anchoredPosition = new Vector2(160, -130);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        private static GameObject Box(string name, Transform parent, Vector2 position, Vector2 size, Color color)
        { var go = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image)); go.transform.SetParent(parent, false); var r = go.GetComponent<RectTransform>(); r.anchorMin = r.anchorMax = r.pivot = new Vector2(.5f, .5f); r.anchoredPosition = position; r.sizeDelta = size; go.GetComponent<UnityEngine.UI.Image>().color = color; return go; }
        private static void Anchor(GameObject go, Vector2 anchor) { var r = go.GetComponent<RectTransform>(); r.anchorMin = r.anchorMax = anchor; }
        private static TMP_Text Label(string name, Transform parent, Vector2 position, Vector2 size, float fontSize)
        { var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)); go.transform.SetParent(parent, false); var r = go.GetComponent<RectTransform>(); r.sizeDelta = size; r.anchoredPosition = position; var label = go.GetComponent<TextMeshProUGUI>(); label.font = Font; label.fontSize = fontSize; label.color = TextColor; label.alignment = TextAlignmentOptions.MidlineLeft; label.textWrappingMode = TextWrappingModes.Normal; label.raycastTarget = false; label.text = ""; return label; }
        private static UnityEngine.UI.Button Button(string name, Transform parent, Vector2 position, Vector2 size)
        { var go = Box(name, parent, position, size, Accent); var button = go.AddComponent<UnityEngine.UI.Button>(); var label = Label("Label", go.transform, Vector2.zero, size - new Vector2(16, 8), 26); label.alignment = TextAlignmentOptions.Center; return button; }
        private static GameObject SavePrefab(GameObject go, string path)
        { Folder(Path.GetDirectoryName(path).Replace('\\', '/')); try { return PrefabUtility.SaveAsPrefabAsset(go, path); } finally { UnityEngine.Object.DestroyImmediate(go); } }
        private static T Definition<T>(string path, Action<SerializedObject> configure) where T : ScriptableObject
        { var value = AssetDatabase.LoadAssetAtPath<T>(path); if (value != null) return value; value = ScriptableObject.CreateInstance<T>(); var so = new SerializedObject(value); configure(so); so.ApplyModifiedPropertiesWithoutUndo(); Folder(Path.GetDirectoryName(path).Replace('\\', '/')); AssetDatabase.CreateAsset(value, path); return value; }
        private static void Folder(string path) { if (AssetDatabase.IsValidFolder(path)) return; var parent = Path.GetDirectoryName(path).Replace('\\', '/'); Folder(parent); AssetDatabase.CreateFolder(parent, Path.GetFileName(path)); }
        private static void Set(UnityEngine.Object target, string name, UnityEngine.Object value) { var so = new SerializedObject(target); so.FindProperty(name).objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        private static void SetMissing(UnityEngine.Object target, string name, UnityEngine.Object value) { var so = new SerializedObject(target); if (so.FindProperty(name).objectReferenceValue == null) { so.FindProperty(name).objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); } }
        private static void Set(UnityEngine.Object target, string name, UnityEngine.Object[] values) { var so = new SerializedObject(target); var p = so.FindProperty(name); p.arraySize = values.Length; for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i]; so.ApplyModifiedPropertiesWithoutUndo(); }
    }
}
