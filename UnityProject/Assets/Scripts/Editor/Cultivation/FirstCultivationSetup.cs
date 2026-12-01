using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace DoomInc.Prototype.Editor
{
    public static class FirstCultivationSetup
    {
        public const string DefinitionPath = "Assets/SO/Production/FirstPortableCultivation.asset";
        public const string DiagnosticScene = "Assets/Scenes/Diagnostics/Cultivation/FirstCultivation.unity";
        private const string UiPath = "Assets/Prefabs/UI/Cultivation/Temp_FirstCultivation.prefab";
        private static readonly Color Panel = new Color(.035f,.075f,.08f,.97f), Accent = new Color(.22f,.58f,.42f), Ink = new Color(.91f,.96f,.88f);
        private static TMP_FontAsset Font => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/Mulmaru/MulmaruDynamic.asset");
        [MenuItem("Tools/Doom Inc/Cultivation/Prepare First Cultivation")]
        public static void Prepare()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetActiveScene().isDirty) throw new InvalidOperationException("Stop Play and save current scene first.");
            string original = SceneManager.GetActiveScene().path;
            try
            {
                var protagonistSprite = MakeSprite("Protagonist", false, false); var assistantSprite = MakeSprite("Assistant", true, false); var tool = MakeSprite("PortableCultivator", true, true);
                var protagonistPortrait = MakeSprite("ProtagonistPortrait", false, false); var assistantPortrait = MakeSprite("AssistantPortrait", true, false);
                var protagonist = Definition<CharacterBalanceDefinition>("Assets/SO/Character/ProtagonistBalance.asset", s => { Str(s,"definitionId","protagonist"); s.FindProperty("role").enumValueIndex = 0; });
                var assistant = Definition<CharacterBalanceDefinition>("Assets/SO/Character/AssistantBalance.asset", s => { Str(s,"definitionId","assistant"); s.FindProperty("role").enumValueIndex = 1; });
                var biomass = Resource("StarterBiomass","biomass","first.biomass"); var wood = Resource("Wood","wood","first.wood"); var stone = Resource("Stone","stone","first.stone");
                var trait = Definition<TraitDefinition>("Assets/SO/Creature/Traits/Swift.asset", s => { Str(s,"definitionId","swift"); Str(s,"displayNameKey","first.trait_swift"); });
                var mint = AssetDatabase.LoadAssetAtPath<CreatureBalanceDefinition>(PrefabAuthoringSetup.CreatureBalancePath);
                var mintSo = new SerializedObject(mint); mintSo.FindProperty("birthTrait").objectReferenceValue = trait; mintSo.FindProperty("traitProbability").floatValue = .25f; mintSo.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(mint);
                var natural = AssetDatabase.LoadAssetAtPath<NaturalObjectDefinition>("Assets/SO/World/StarterBiomass.asset"); var ns = new SerializedObject(natural); ns.FindProperty("resource").objectReferenceValue = biomass; ns.FindProperty("initialQuantity").intValue = 50; ns.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(natural);
                var meeting = MakeDialogue("FirstMeeting","first-meeting", new[] { "first.meeting_1", "first.meeting_2" }, protagonistPortrait, assistantPortrait);
                var guide = MakeDialogue("FirstCultivationGuide","first-guide", new[] { "first.guide_1" }, protagonistPortrait, assistantPortrait);
                var definition = Definition<PortableCultivationDefinition>(DefinitionPath, s => { Ref(s,"protagonist",protagonist); Ref(s,"assistant",assistant); Ref(s,"creature",mint); Ref(s,"biomass",biomass); Ref(s,"wood",wood); Ref(s,"stone",stone); Ref(s,"meeting",meeting); Ref(s,"guide",guide); });
                var pView = CharacterPrefab("Protagonist", protagonistSprite, null); var aView = CharacterPrefab("Assistant", assistantSprite, tool);
                ItemPrefab(); CreateUI(); AssetDatabase.SaveAssets();
                ConnectScene(WorldFoundationSetup.LaboratoryScene);
                if (!File.Exists(DiagnosticScene)) { Folder(Path.GetDirectoryName(DiagnosticScene).Replace('\\','/')); EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), DiagnosticScene, true); }
                ConnectScene(DiagnosticScene);
                AssetDatabase.SaveAssets();
            }
            finally { if (!string.IsNullOrEmpty(original)) EditorSceneManager.OpenScene(original); }
        }
        private static void ConnectScene(string path)
        {
            var scene = EditorSceneManager.OpenScene(path); var entry = UnityEngine.Object.FindFirstObjectByType<PrototypeLaboratoryEntry>();
            if (entry == null) throw new InvalidOperationException("Missing laboratory entry.");
            var ui = UnityEngine.Object.FindFirstObjectByType<FirstCultivationView>();
            if (ui == null) ui = ((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(UiPath))).GetComponent<FirstCultivationView>();
            Set(entry,"cultivationDefinition",AssetDatabase.LoadAssetAtPath<PortableCultivationDefinition>(DefinitionPath)); Set(entry,"protagonistPrefab",AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Character/Temp_Protagonist.prefab").GetComponent<PrototypeCharacterView>()); Set(entry,"assistantPrefab",AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Character/Temp_Assistant.prefab").GetComponent<PrototypeCharacterView>()); Set(entry,"groundItemPrefab",AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Resource/Temp_GroundBundle.prefab").GetComponent<PrototypeItemView>()); Set(entry,"firstCultivationView",ui);
            EditorSceneManager.SaveScene(scene);
        }
        public static PrototypeDefinitionCatalog Catalog()
        {
            var d = AssetDatabase.LoadAssetAtPath<PortableCultivationDefinition>(DefinitionPath);
            return new PrototypeDefinitionCatalog(AssetDatabase.LoadAssetAtPath<PrototypeMapDefinition>("Assets/SO/World/ForestPlainMap.asset"), new[] { d.Creature }, new[] { AssetDatabase.LoadAssetAtPath<FacilityBalanceDefinition>(PrefabAuthoringSetup.FacilityBalancePath) }, new[] { "ForestTree", "StoneDeposit", "StarterBiomass" }.Select(n => AssetDatabase.LoadAssetAtPath<NaturalObjectDefinition>("Assets/SO/World/" + n + ".asset")), d);
        }
        private static PrototypeResourceDefinition Resource(string name,string id,string key) => Definition<PrototypeResourceDefinition>("Assets/SO/Resource/"+name+".asset", s => { Str(s,"definitionId",id); Str(s,"displayNameKey",key); });
        private static DialogueDefinition MakeDialogue(string name,string id,string[] keys,Sprite protagonist,Sprite assistant)
        {
            return Definition<DialogueDefinition>("Assets/SO/Presentation/Dialogue/"+name+".asset", s => {
                Str(s,"definitionId",id); Ref(s,"leftPortrait",assistant); Ref(s,"rightPortrait",protagonist);
                var lines=s.FindProperty("lines"); lines.arraySize=keys.Length;
                for(int i=0;i<keys.Length;i++) { var line=lines.GetArrayElementAtIndex(i); line.FindPropertyRelative("textKey").stringValue=keys[i]; line.FindPropertyRelative("speaker").enumValueIndex=keys.Length==1 ? 1 : i; }
            });
        }
        private static PrototypeCharacterView CharacterPrefab(string name,Sprite sprite,Sprite tool)
        {
            string path="Assets/Prefabs/Character/Temp_"+name+".prefab";
            var existing=AssetDatabase.LoadAssetAtPath<GameObject>(path); if(existing!=null)return existing.GetComponent<PrototypeCharacterView>();
            var go=new GameObject("Temp_"+name); var view=go.AddComponent<PrototypeCharacterView>();
            var body=new GameObject("Body").AddComponent<SpriteRenderer>(); body.transform.SetParent(go.transform,false);body.sprite=sprite; Set(view,"body",body);
            var ring=new GameObject("GuideHighlight").AddComponent<SpriteRenderer>();ring.transform.SetParent(go.transform,false);ring.sprite=MakeSprite("GuideHighlight",true,true);ring.color=new Color(.8f,1,.3f,.55f);ring.transform.localScale=new Vector3(1.45f,.4f,1);ring.transform.localPosition=new Vector3(0,-.35f);ring.enabled=false;Set(view,"highlight",ring);
            if(tool!=null) { var r=new GameObject("PortableTool").AddComponent<SpriteRenderer>();r.transform.SetParent(go.transform,false);r.sprite=tool;r.transform.localPosition=new Vector3(.42f,-.12f);r.transform.localScale=Vector3.one*.6f;Set(view,"portableTool",r); }
            return SavePrefab(go,path).GetComponent<PrototypeCharacterView>();
        }
        private static PrototypeItemView ItemPrefab()
        {
            string path="Assets/Prefabs/Resource/Temp_GroundBundle.prefab";var old=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(old!=null)return old.GetComponent<PrototypeItemView>();
            var go=new GameObject("Temp_GroundBundle");var r=go.AddComponent<SpriteRenderer>();r.sprite=MakeSprite("GroundBundle",false,true);r.sortingOrder=-20;
            var view=go.AddComponent<PrototypeItemView>();Set(view,"body",r);return SavePrefab(go,path).GetComponent<PrototypeItemView>();
        }
        private static Sprite MakeSprite(string name,bool assistant,bool tool)
        {
            string path="Assets/Sprites/"+(name=="GroundBundle"?"Resource/":"Character/")+"Temp_"+name+".png";
            if(!File.Exists(path))
            {
                Folder(Path.GetDirectoryName(path).Replace('\\','/')); var t=new Texture2D(32,48,TextureFormat.RGBA32,false);
                for(int y=0;y<48;y++) for(int x=0;x<32;x++)
                {
                    Color c=Color.clear;
                    if(tool) { if(x>=6&&x<26&&y>=10&&y<34)c=new Color(.65f,.85f,.64f); if(x>=12&&x<20&&y>=34&&y<40)c=new Color(.45f,.55f,.52f); }
                    else
                    {
                        if(y>=5&&y<13&&((x>=9&&x<14)||(x>=18&&x<23)))c=new Color(.13f,.19f,.21f);
                        if(y>=13&&y<31&&x>=7&&x<25)c=assistant?new Color(.83f,.91f,.86f):new Color(.34f,.28f,.46f);
                        if(y>=31&&y<42&&x>=9&&x<23)c=new Color(.91f,.73f,.52f);
                        if(y>=40&&y<44&&x>=7&&x<25)c=assistant?new Color(.25f,.46f,.39f):new Color(.2f,.16f,.28f);
                        if(y==36&&(x==12||x==19))c=new Color(.08f,.11f,.12f);
                        if(assistant&&y>=20&&y<25&&x>=18&&x<23)c=new Color(.3f,.66f,.55f);
                    }
                    t.SetPixel(x,y,c);
                }
                t.Apply();File.WriteAllBytes(path,t.EncodeToPNG());UnityEngine.Object.DestroyImmediate(t);AssetDatabase.ImportAsset(path);
                var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spritePixelsPerUnit=32;importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        private static FirstCultivationView CreateUI()
        {
            var old=AssetDatabase.LoadAssetAtPath<GameObject>(UiPath);if(old!=null)return old.GetComponent<FirstCultivationView>();
            var root=new GameObject("FirstCultivationHUD",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));root.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;root.GetComponent<Canvas>().sortingOrder=20;
            var scaler=root.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            var view=root.AddComponent<FirstCultivationView>();
            var objective=Label("Objective",root.transform,new Vector2(300,-145),new Vector2(520,60),27);Anchor(objective.gameObject,new Vector2(0,1));Set(view,"objective",objective);
            var panel=Box("AssistantPanel",root.transform,new Vector2(270,-425),new Vector2(460,470),Panel);Anchor(panel,new Vector2(0,1));
            Set(view,"heading",Label("Heading",panel.transform,new Vector2(0,185),new Vector2(408,80),32));
            Set(view,"details",Label("Details",panel.transform,new Vector2(0,15),new Vector2(408,250),25));
            var bar=Box("Progress",panel.transform,new Vector2(0,-130),new Vector2(408,12),new Color(.13f,.22f,.22f));var fill=Box("Fill",bar.transform,Vector2.zero,new Vector2(408,12),Accent).GetComponent<UnityEngine.UI.Image>();fill.type=UnityEngine.UI.Image.Type.Filled;fill.fillMethod=UnityEngine.UI.Image.FillMethod.Horizontal;Set(view,"progressFill",fill);
            var action=Button("Cultivate",panel.transform,new Vector2(0,-185),new Vector2(408,60),out var actionText);Set(view,"cultivate",action);Set(view,"actionLabel",actionText);
            var tutorial=Button("TutorialOption",root.transform,new Vector2(270,-700),new Vector2(460,54),out var tutorialText);Anchor(tutorial.gameObject,new Vector2(0,1));Set(view,"tutorial",tutorial);Set(view,"tutorialLabel",tutorialText);
            var birth=Box("BirthNotification",root.transform,new Vector2(0,205),new Vector2(900,92),Panel);Anchor(birth,new Vector2(.5f,0));Set(view,"birthPanel",birth);Set(view,"birthLabel",Label("Message",birth.transform,new Vector2(-75,0),new Vector2(710,64),26));var dismiss=Button("Dismiss",birth.transform,new Vector2(370,0),new Vector2(100,50),out var dismissText);dismissText.text="×";Set(view,"dismissBirth",dismiss);birth.SetActive(false);
            var overlay=Box("DialogueOverlay",root.transform,Vector2.zero,new Vector2(1920,1080),new Color(0,0,0,.24f));var dv=overlay.AddComponent<DialogueView>();
            var dialog=Box("DialoguePanel",overlay.transform,new Vector2(0,-300),new Vector2(1760,350),Panel);
            var left=Box("LeftPortrait",dialog.transform,new Vector2(-700,0),new Vector2(220,290),Color.white).GetComponent<UnityEngine.UI.Image>();left.preserveAspect=true;
            var right=Box("RightPortrait",dialog.transform,new Vector2(700,0),new Vector2(220,290),Color.white).GetComponent<UnityEngine.UI.Image>();right.preserveAspect=true;
            Set(dv,"leftPortrait",left);Set(dv,"rightPortrait",right);Set(dv,"speaker",Label("Speaker",dialog.transform,new Vector2(0,115),new Vector2(1050,60),32));Set(dv,"message",Label("Message",dialog.transform,new Vector2(0,15),new Vector2(1050,150),30));
            var next=Button("Next",dialog.transform,new Vector2(420,-115),new Vector2(210,58),out var nextText);Set(dv,"next",next);Set(dv,"nextLabel",nextText);Set(view,"dialogue",dv);
            return SavePrefab(root,UiPath).GetComponent<FirstCultivationView>();
        }
        private static GameObject Box(string name,Transform parent,Vector2 position,Vector2 size,Color color)
        { var go=new GameObject(name,typeof(RectTransform),typeof(UnityEngine.UI.Image));go.transform.SetParent(parent,false);var r=(RectTransform)go.transform;r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=position;r.sizeDelta=size;go.GetComponent<UnityEngine.UI.Image>().color=color;return go; }
        private static void Anchor(GameObject go,Vector2 anchor) { var r=(RectTransform)go.transform;r.anchorMin=r.anchorMax=anchor; }
        private static TMP_Text Label(string name,Transform parent,Vector2 position,Vector2 size,float fontSize)
        { var go=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI));go.transform.SetParent(parent,false);var r=(RectTransform)go.transform;r.sizeDelta=size;r.anchoredPosition=position;var t=go.GetComponent<TextMeshProUGUI>();t.font=Font;t.fontSize=fontSize;t.color=Ink;t.textWrappingMode=TextWrappingModes.Normal;t.alignment=TextAlignmentOptions.MidlineLeft;t.raycastTarget=false;t.text="";return t; }
        private static UnityEngine.UI.Button Button(string name,Transform parent,Vector2 position,Vector2 size,out TMP_Text label)
        { var go=Box(name,parent,position,size,Accent);var button=go.AddComponent<UnityEngine.UI.Button>();label=Label("Label",go.transform,Vector2.zero,size-new Vector2(16,8),25);label.alignment=TextAlignmentOptions.Center;return button; }
        private static T Definition<T>(string path,Action<SerializedObject> configure) where T:ScriptableObject
        { var old=AssetDatabase.LoadAssetAtPath<T>(path);if(old!=null)return old;var value=ScriptableObject.CreateInstance<T>();var so=new SerializedObject(value);configure(so);so.ApplyModifiedPropertiesWithoutUndo();Folder(Path.GetDirectoryName(path).Replace('\\','/'));AssetDatabase.CreateAsset(value,path);return value; }
        private static GameObject SavePrefab(GameObject go,string path)
        { Folder(Path.GetDirectoryName(path).Replace('\\','/'));try{return PrefabUtility.SaveAsPrefabAsset(go,path);}finally{UnityEngine.Object.DestroyImmediate(go);} }
        private static void Folder(string path) { if(AssetDatabase.IsValidFolder(path))return;Folder(Path.GetDirectoryName(path).Replace('\\','/'));AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\','/'),Path.GetFileName(path)); }
        private static void Str(SerializedObject s,string field,string value)=>s.FindProperty(field).stringValue=value;
        private static void Ref(SerializedObject s,string field,UnityEngine.Object value)=>s.FindProperty(field).objectReferenceValue=value;
        private static void Set(UnityEngine.Object target,string field,UnityEngine.Object value) { var s=new SerializedObject(target);Ref(s,field,value);s.ApplyModifiedPropertiesWithoutUndo(); }
    }
}
