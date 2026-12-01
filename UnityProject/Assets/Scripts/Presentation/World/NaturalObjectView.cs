using UnityEngine;
namespace DoomInc.Prototype
{
    public sealed class NaturalObjectView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer target;
        public void Bind(NaturalObjectState state, Vector2 position) { transform.position = position; target.sprite = state.Definition.Sprite; }
    }
}
