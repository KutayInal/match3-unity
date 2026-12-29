using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MatchThree.Game
{
    /// <summary>Reads mouse or touch with whichever input system the project uses.</summary>
    public static class PointerInput
    {
#if ENABLE_INPUT_SYSTEM
        public static bool WasPressed => Pointer.current != null && Pointer.current.press.wasPressedThisFrame;
        public static bool IsHeld => Pointer.current != null && Pointer.current.press.isPressed;
        public static Vector2 ScreenPosition =>
            Pointer.current != null ? Pointer.current.position.ReadValue() : Vector2.zero;
#else
        public static bool WasPressed => Input.GetMouseButtonDown(0);
        public static bool IsHeld => Input.GetMouseButton(0);
        public static Vector2 ScreenPosition => Input.mousePosition;
#endif
    }
}
