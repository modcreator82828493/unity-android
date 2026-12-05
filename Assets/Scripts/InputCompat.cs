using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Ввод, который работает и с новым Input System (по умолчанию в Unity 6), и со старым Input Manager.
// Мышь и касание на телефоне обрабатываются одинаково.
public static class InputCompat
{
    public static bool PrimaryDown
    {
        get
        {
#if ENABLE_INPUT_SYSTEM
            var p = Pointer.current;
            return p != null && p.press.wasPressedThisFrame;
#else
            return Input.GetMouseButtonDown(0);
#endif
        }
    }

    public static bool PrimaryUp
    {
        get
        {
#if ENABLE_INPUT_SYSTEM
            var p = Pointer.current;
            return p != null && p.press.wasReleasedThisFrame;
#else
            return Input.GetMouseButtonUp(0);
#endif
        }
    }

    public static Vector2 PointerPos
    {
        get
        {
#if ENABLE_INPUT_SYSTEM
            var p = Pointer.current;
            return p != null ? p.position.ReadValue() : Vector2.zero;
#else
            return Input.mousePosition;
#endif
        }
    }

    public static bool SpacePressed
    {
        get
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Space);
#endif
        }
    }
}
