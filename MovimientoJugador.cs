using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Mueve al jugador con WASD o las flechas.
// Usa un CharacterController para chocar con las paredes del laberinto.
// El jugador gira para mirar hacia donde camina.
[RequireComponent(typeof(CharacterController))]
public class MovimientoJugador : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 3.5f;
    public float velocidadGiro = 720f;   // grados por segundo
    public float gravedad = -20f;

    CharacterController controller;
    float velocidadVertical;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        Vector2 entrada = LeerEntrada();

        // W/arriba = +Z (hacia el fondo de la pantalla), D/derecha = +X
        Vector3 direccion = new Vector3(entrada.x, 0f, entrada.y);
        if (direccion.sqrMagnitude > 1f) direccion.Normalize();

        // Girar suavemente hacia la dirección de movimiento
        if (direccion.sqrMagnitude > 0.001f)
        {
            Quaternion objetivo = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, objetivo, velocidadGiro * Time.deltaTime);
        }

        // Gravedad para que se mantenga pegado al piso
        if (controller.isGrounded && velocidadVertical < 0f) velocidadVertical = -2f;
        velocidadVertical += gravedad * Time.deltaTime;

        Vector3 movimiento = direccion * velocidad + Vector3.up * velocidadVertical;
        controller.Move(movimiento * Time.deltaTime);
    }

    Vector2 LeerEntrada()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard teclado = Keyboard.current;
        if (teclado == null) return Vector2.zero;

        float x = 0f, y = 0f;
        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed)  x -= 1f;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) x += 1f;
        if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed)  y -= 1f;
        if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed)    y += 1f;
        return new Vector2(x, y);
#else
        return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
    }
}
