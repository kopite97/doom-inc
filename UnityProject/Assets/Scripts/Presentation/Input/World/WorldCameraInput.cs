using UnityEngine;
using UnityEngine.InputSystem;
namespace DoomInc.Prototype
{
    public sealed class WorldCameraInput : MonoBehaviour
    {
        [SerializeField] private Camera worldCamera;
        private Vector2 previous;
        private bool dragging;
        public Camera Camera => worldCamera;
        public void ResetPosition(MapSpatialState map) { worldCamera.transform.position = new Vector3(map.Width / 2f, map.Height / 2f, -10); worldCamera.orthographicSize = 12; dragging = false; }
        public void Process(float seconds, MapSpatialState map, bool blocked)
        {
            var mouse = Mouse.current; var keyboard = Keyboard.current;
            if (mouse != null)
            {
                Vector2 point = mouse.position.ReadValue();
                if (!blocked)
                {
                    float scroll = mouse.scroll.ReadValue().y;
                    if (scroll != 0) worldCamera.orthographicSize = Mathf.Clamp(worldCamera.orthographicSize - Mathf.Sign(scroll) * 1.2f, 5, 45);
                    if (dragging && mouse.middleButton.isPressed) worldCamera.transform.position += worldCamera.ScreenToWorldPoint(previous) - worldCamera.ScreenToWorldPoint(point);
                }
                dragging = !blocked && mouse.middleButton.isPressed; previous = point;
            }
            if (keyboard != null && !blocked)
            {
                Vector2 axis = new Vector2((keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1 : 0), (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1 : 0));
                worldCamera.transform.position += (Vector3)(axis.normalized * (worldCamera.orthographicSize * 1.8f * seconds));
            }
            Clamp(map);
        }
        public void Clamp(MapSpatialState map)
        {
            var p = worldCamera.transform.position; float halfY = worldCamera.orthographicSize, halfX = halfY * worldCamera.aspect;
            p.x = halfX * 2 >= map.Width ? map.Width / 2f : Mathf.Clamp(p.x, halfX, map.Width - halfX);
            p.y = halfY * 2 >= map.Height ? map.Height / 2f : Mathf.Clamp(p.y, halfY, map.Height - halfY); worldCamera.transform.position = p;
        }
    }
}
