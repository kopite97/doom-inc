using UnityEngine;
namespace DoomInc.Prototype
{
    public static class PrototypeTutorialSettings
    {
        // App preference, deliberately outside run snapshots.
        public const string Key = "DoomInc.Prototype.Tutorial";
        public static bool Enabled => PlayerPrefs.GetInt(Key, 1) != 0;
        public static void Set(bool value) { PlayerPrefs.SetInt(Key, value ? 1 : 0); PlayerPrefs.Save(); }
    }
}
