using UnityEngine;
namespace DoomInc.Prototype
{
    public sealed class WorldSelectionView : MonoBehaviour
    {
        [SerializeField] private LineRenderer outline;
        private readonly Vector3[] corners = new Vector3[5];
        public void Show(SpatialEntry entry, Vector2 center)
        {
            outline.enabled = entry != null; if (entry == null) return;
            float x = entry.Bounds.width / 2f + .12f, y = entry.Bounds.height / 2f + .12f;
            corners[0] = center + new Vector2(-x, -y); corners[1] = center + new Vector2(x, -y);
            corners[2] = center + new Vector2(x, y); corners[3] = center + new Vector2(-x, y); corners[4] = corners[0];
            outline.positionCount = 5; outline.SetPositions(corners);
        }
    }
}
