using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    CharacterController body;
    Transform cam;
    float pitch = 10;
    public Transform Hand => cam;
    void Awake()
    {
        body = gameObject.AddComponent<CharacterController>();
        body.height = 1.8f; body.radius = .35f;
        var c = Camera.main ? Camera.main : new GameObject("Camera").AddComponent<Camera>();
        cam = c.transform; cam.SetParent(transform);
        cam.localPosition = new Vector3(0, .65f, 0); cam.localRotation = Quaternion.Euler(pitch, 0, 0);
    }
    void Update()
    {
        var g = GameManager.I;
        if (g.State != GameState.Playing) return;
        Vector2 move = g.joystick.Move, look = g.joystick.Look;
        var k = Keyboard.current;
        if (k != null)
        {
            if (k.wKey.isPressed) move.y = 1; if (k.sKey.isPressed) move.y = -1;
            if (k.aKey.isPressed) move.x = -1; if (k.dKey.isPressed) move.x = 1;
        }
        transform.Rotate(0, look.x * .15f, 0);
        pitch = Mathf.Clamp(pitch - look.y * .15f, -60, 60);
        cam.localRotation = Quaternion.Euler(pitch, 0, 0);
        body.SimpleMove((transform.right * move.x + transform.forward * move.y) * 4.5f);
    }
}
