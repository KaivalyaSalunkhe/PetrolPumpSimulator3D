using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public struct Pointer2D { public int id; public Vector2 pos, delta; public bool began; }
[DefaultExecutionOrder(-10)]
public class MobileJoystick : MonoBehaviour
{
    public readonly List<Pointer2D> pointers = new List<Pointer2D>();
    public Vector2 Move, Look, origin, knob;
    int moveId = -1, lookId = -1;
    public float Scale => Screen.height / 720f;

    void Update()
    {
        pointers.Clear();
        if (Touchscreen.current != null)
            foreach (var t in Touchscreen.current.touches)
                if (t.press.isPressed || t.press.wasPressedThisFrame)
                    Add(t.touchId.ReadValue(), t.position.ReadValue(), t.delta.ReadValue(), t.press.wasPressedThisFrame);
        var m = Mouse.current;
        if (pointers.Count == 0 && m != null && m.leftButton.isPressed)
            Add(0, m.position.ReadValue(), m.delta.ReadValue(), m.leftButton.wasPressedThisFrame);

        Move = Look = Vector2.zero;
        bool moving = false, looking = false;
        foreach (var p in pointers)
        {
            if (p.began && !GameManager.I.ui.OverButton(p.pos))
            {
                if (p.pos.x < Screen.width / Scale / 2) { moveId = p.id; origin = p.pos; }
                else lookId = p.id;
            }
            if (p.id == moveId) { moving = true; knob = origin + Vector2.ClampMagnitude(p.pos - origin, 80); Move = (knob - origin) / 80; Move.y = -Move.y; }
            if (p.id == lookId) { looking = true; Look = p.delta / Scale; }
        }
        if (!moving) moveId = -1;
        if (!looking) lookId = -1;
    }
    // Converts to a 720-high UI space with y pointing down.
    void Add(int id, Vector2 pos, Vector2 delta, bool began) =>
        pointers.Add(new Pointer2D { id = id, pos = new Vector2(pos.x, Screen.height - pos.y) / Scale, delta = delta, began = began });
    public bool Moving => moveId != -1;
}
