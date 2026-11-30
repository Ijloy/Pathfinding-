using UnityEngine;

// Cámara en picado que sigue al jugador con un movimiento suave.
// Va en la Main Camera. Si no asignas el objetivo, busca el objeto "Jugador".
public class CamaraSeguimiento : MonoBehaviour
{
    public Transform objetivo;

    [Tooltip("Posición de la cámara respecto al jugador (arriba y un poco atrás)")]
    public Vector3 desplazamiento = new Vector3(0f, 9f, -3f);

    [Tooltip("Tiempo de suavizado; más alto = cámara más lenta")]
    public float suavizado = 0.15f;

    [Tooltip("Altura del punto del jugador al que mira la cámara")]
    public float alturaMirada = 0.4f;

    Vector3 velocidad;

    void Start()
    {
        if (objetivo == null)
        {
            GameObject jugador = GameObject.Find("Jugador");
            if (jugador != null) objetivo = jugador.transform;
        }

        if (objetivo != null)
        {
            transform.position = objetivo.position + desplazamiento;
        }

        // Ángulo fijo: siempre mira al jugador desde la misma inclinación
        transform.rotation = Quaternion.LookRotation(-desplazamiento + Vector3.up * alturaMirada);
    }

    void LateUpdate()
    {
        if (objetivo == null) return;

        Vector3 destino = objetivo.position + desplazamiento;
        transform.position = Vector3.SmoothDamp(transform.position, destino, ref velocidad, suavizado);
    }
}
