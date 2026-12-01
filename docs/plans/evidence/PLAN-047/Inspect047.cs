using System; using System.Linq; using System.Threading.Tasks; using DoomInc.Prototype; using UnityEngine; using UnityEditor; using UnityEngine.Localization.Settings; using UnityEngine.UI; using TMPro;
public static class Inspect047 {
 public static void Size(int width,int height) { DoomInc.Prototype.Editor.PrefabAuthoringSetup.SetCaptureSize(width,height); }
 public static object RestoreSize() {return DoomInc.Prototype.Editor.PrefabAuthoringSetup.RestoreCaptureSize();}
 public static string Reload(bool enabled) { EditorSettings.enterPlayModeOptions=enabled ? EnterPlayModeOptions.None : EnterPlayModeOptions.DisableDomainReload; EditorSettings.enterPlayModeOptionsEnabled=true; AssetDatabase.SaveAssets(); return "DomainReload="+enabled; }
 public static object Begin(bool domain) { Reload(domain); var state=new {enabled=EditorSettings.enterPlayModeOptionsEnabled, flags=EditorSettings.enterPlayModeOptions.ToString()}; EditorApplication.delayCall+=()=>EditorApplication.isPlaying=true; return state; }
 public static string Validate() { MobileGame.Foundation.Editor.LocalizationCsvTools.ValidateImported(); return "Localization imported tables match reviewed source."; }
 public static async Task<object> State(string phase,string language) {
  var e=UnityEngine.Object.FindFirstObjectByType<PrototypeLaboratoryEntry>(); for(int i=0;i<300&&!e.Ready;i++) await Task.Yield(); if(!e.Ready)throw new Exception(e.InitializationError);
  e.GetComponent<WorldUpdateDriver>().enabled=false;
  LocalizationSettings.SelectedLocale=LocalizationSettings.AvailableLocales.GetLocale(language); await LocalizationSettings.StringDatabase.GetTableAsync("PrototypeWorld").Task;
  e.NewSession();e.Advance(0);
  if(phase!="start") { for(int i=0;i<10&&e.Session.Dialogue.Current!=null;i++){e.FirstView.DialogueView.NextButton.onClick.Invoke();e.Advance(0);}var a=e.Session.Characters.FindRole(CharacterRole.Assistant);e.Select(a.Id);e.Advance(0);
   if(phase!="assistant"){e.FirstView.CultivateButton.onClick.Invoke();for(int i=0;i<2000 && (phase=="birth"?!e.Session.Progress.FirstBirthComplete:(e.Session.Cycle.Progress<10));i++)e.Advance(.05f);if(phase=="birth")e.Select(e.Session.Creatures.States.Single().Id);e.Advance(0);}
  }
  e.Hud.Refresh();Canvas.ForceUpdateCanvases();foreach(var t in UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None))t.ForceMeshUpdate();
  return new{phase,language,domainReload=!EditorSettings.enterPlayModeOptionsEnabled || (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload)==0,humans=e.CharacterViewCount,creatures=e.CreatureViewCount,time=e.Session.GameSeconds,progress=e.Session.Cycle?.Progress,overflow=UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None).Where(t=>t.isTextOverflowing).Select(t=>t.name+":"+t.text).ToArray()};
 }
}