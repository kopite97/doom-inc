using UnityEngine;
namespace DoomInc.Prototype
{
    public sealed class WorldUpdateDriver : MonoBehaviour
    {
        [SerializeField] private PrototypeLaboratoryEntry entry;
        private void Update() { if (entry != null) entry.Advance(Time.unscaledDeltaTime); }
    }
}
