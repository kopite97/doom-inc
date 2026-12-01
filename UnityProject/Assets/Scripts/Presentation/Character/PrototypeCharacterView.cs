using UnityEngine;
namespace DoomInc.Prototype
{
    public sealed class PrototypeCharacterView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private SpriteRenderer portableTool;
        [SerializeField] private SpriteRenderer highlight;
        public CharacterRuntimeState State { get; private set; }
        public void Bind(CharacterRuntimeState state) { State = state; }
        public void Present(Vector2 position, double gameSeconds, bool emphasized)
        {
            transform.position = position;
            body.sortingOrder = 3; // Same actor layer as the prototype creature, above the ground tilemap.
            bool moving = State.Movement.InSegment;
            body.transform.localPosition = new Vector3(0, moving ? Mathf.Abs(Mathf.Sin((float)gameSeconds * 10)) * .05f : 0, 0);
            if (portableTool != null)
            {
                portableTool.sortingOrder = body.sortingOrder + 1;
                bool working = State.Work != null && (State.Work.Activity == AssistantActivity.Harvesting || State.Work.Activity == AssistantActivity.Cultivating);
                portableTool.color = working ? Color.Lerp(Color.white, new Color(.5f,1,.7f), .5f + .5f * Mathf.Sin((float)gameSeconds * 4)) : Color.white;
            }
            if (highlight != null) { highlight.enabled = emphasized; highlight.sortingOrder = body.sortingOrder - 1; }
        }
        private void OnDisable() { State = null; }
    }
}
