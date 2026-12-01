using UnityEngine;
namespace DoomInc.Prototype
{
    public sealed class PrototypeItemView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer body;
        public void Bind(PrototypeItemState state, string woodId)
        { transform.position = state.Cell.Center; body.color = state.ResourceId == woodId ? new Color(.76f,.57f,.35f) : new Color(.65f,.72f,.76f); }
    }
}
