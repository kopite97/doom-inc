using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace DoomInc.Prototype
{
    public sealed class SaveRecoveryView : MonoBehaviour
    {
        [SerializeField] private TMP_Text message;
        [SerializeField] private Button confirm, cancel;
        private Action confirmAction;
        public bool Visible => gameObject.activeSelf;
        private void Awake() { confirm.onClick.AddListener(Confirm); cancel.onClick.AddListener(Close); }
        public void Show(string text, Action action) { message.text = text; confirmAction = action; gameObject.SetActive(true); }
        public void Confirm() { var action = confirmAction; Close(); action?.Invoke(); }
        public void Close() { confirmAction = null; gameObject.SetActive(false); }
        public void SetLabels(string yes, string no) { confirm.GetComponentInChildren<TMP_Text>().text = yes; cancel.GetComponentInChildren<TMP_Text>().text = no; }
    }
}
