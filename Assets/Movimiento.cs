using UnityEngine;
using UnityEngine.InputSystem;

public class Movimiento : MonoBehaviour
{
    public float velocidad = 5f;

    void Update()
    {
        Vector2 entrada = Gamepad.current != null
            ? Gamepad.current.leftStick.ReadValue()
            : Vector2.zero;

        var t = Keyboard.current;
        if (t != null)
        {
            entrada.x += (t.dKey.isPressed ? 1 : 0) - (t.aKey.isPressed ? 1 : 0);
            entrada.y += (t.wKey.isPressed ? 1 : 0) - (t.sKey.isPressed ? 1 : 0);
        }

        entrada = Vector2.ClampMagnitude(entrada, 1f);
        var direccion = new Vector3(entrada.x, 0, entrada.y);
        transform.position += direccion * velocidad * Time.deltaTime;
    }
}