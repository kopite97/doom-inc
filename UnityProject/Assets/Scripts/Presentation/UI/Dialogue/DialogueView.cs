using TMPro;
using UnityEngine;
namespace DoomInc.Prototype
{
    public sealed class DialogueView : MonoBehaviour
    {
        [SerializeField] private TMP_Text speaker, message, nextLabel;
        [SerializeField] private UnityEngine.UI.Image leftPortrait, rightPortrait;
        [SerializeField] private UnityEngine.UI.Button next;
        private PrototypeSession session;
        public UnityEngine.UI.Button NextButton => next;
        public void Bind(PrototypeSession owner)
        { session = owner; next.onClick.RemoveAllListeners(); next.onClick.AddListener(() => session.Dialogue.Next()); }
        public void Present()
        {
            var definition = session.Dialogue.Current;
            gameObject.SetActive(definition != null);
            if (definition == null) return;
            var line = definition.Lines[session.Progress.DialogueLine];
            speaker.text = WorldHudView.Text(line.speaker == CharacterRole.Assistant ? "first.assistant" : "first.protagonist");
            message.text = WorldHudView.Text(line.textKey); nextLabel.text = WorldHudView.Text("first.next");
            leftPortrait.sprite = definition.LeftPortrait; rightPortrait.sprite = definition.RightPortrait;
            leftPortrait.color = line.speaker == definition.LeftRole ? Color.white : new Color(.5f,.55f,.55f);
            rightPortrait.color = line.speaker == definition.RightRole ? Color.white : new Color(.5f,.55f,.55f);
        }
    }
}
