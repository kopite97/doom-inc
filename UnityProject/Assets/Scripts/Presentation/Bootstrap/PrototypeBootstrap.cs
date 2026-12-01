using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;
namespace DoomInc.Prototype
{
    public sealed class PrototypeBootstrap : MonoBehaviour
    {
        [SerializeField] private bool developmentEntry;
        public bool Ready { get; private set; }
        private IEnumerator Start()
        { yield return LocalizationSettings.InitializationOperation; Ready = true; if (developmentEntry) OpenDevelopmentWorld(); }
        public void OpenDevelopmentWorld()
        {
            if (!Ready) return;
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/Gameplay/Laboratory/PrototypeLaboratory.unity", new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
#else
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("PrototypeLaboratory");
#endif
        }
    }
}
