using UnityEngine;
using UnityEngine.AI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Perro que obedece órdenes y busca al jugador usando el NavMesh (pathfinding A*).
//   Q = ¡Quieto!  -> el perro se sienta y deja de seguir al jugador.
//   E = ¡Ven!     -> el NavMeshAgent calcula la ruta más corta hasta el jugador
//                    a través del laberinto y la recorre.
// La ruta calculada se dibuja como una línea para ver el resultado del algoritmo.
[RequireComponent(typeof(NavMeshAgent))]
public class Perro : MonoBehaviour
{
    public enum Estado { Sentado, Buscando }

    [Tooltip("Si lo dejas vacío, busca el objeto llamado Jugador")]
    public Transform objetivo;

    [Header("Movimiento")]
    public float distanciaParada = 1.3f;     // se detiene a esta distancia del jugador
    public float velocidadCaminar = 3f;
    public float velocidadCorrer = 6f;
    public float distanciaCorrer = 6f;       // si está más lejos que esto, corre
    public float intervaloRuta = 0.2f;       // cada cuánto recalcula la ruta

    [Header("Ruta visible")]
    public bool mostrarRuta = true;
    public Color colorRuta = new Color(0.2f, 0.6f, 1f, 1f);
    public float grosorRuta = 0.15f;

    [Header("Colores del perro")]
    public Color colorBuscando = new Color(0.80f, 0.52f, 0.25f);   // café claro
    public Color colorSentado  = new Color(0.45f, 0.28f, 0.12f);   // café oscuro

    public Estado EstadoActual { get; private set; } = Estado.Sentado;

    NavMeshAgent agente;
    LineRenderer linea;
    Renderer[] renders;
    Vector3 escalaBase;
    float temporizador;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        agente.stoppingDistance = distanciaParada;
        renders = GetComponentsInChildren<Renderer>();
        escalaBase = transform.localScale;

        if (objetivo == null)
        {
            GameObject j = GameObject.Find("Jugador");
            if (j != null) objetivo = j.transform;
        }

        if (mostrarRuta) CrearLinea();
        Sentarse();   // empieza sentado, esperando la orden
    }

    void Update()
    {
        if (TeclaQuieto()) Sentarse();
        if (TeclaVen()) Venir();

        if (EstadoActual == Estado.Buscando && objetivo != null && agente.isOnNavMesh)
        {
            temporizador -= Time.deltaTime;
            if (temporizador <= 0f)
            {
                // Pathfinding: pedir al agente la ruta hasta el jugador
                agente.SetDestination(objetivo.position);
                temporizador = intervaloRuta;
            }

            // Corre si el jugador está lejos, camina si está cerca
            float distancia = Vector3.Distance(transform.position, objetivo.position);
            agente.speed = distancia > distanciaCorrer ? velocidadCorrer : velocidadCaminar;
        }

        DibujarRuta();
    }

    public void Sentarse()
    {
        EstadoActual = Estado.Sentado;
        if (agente.isOnNavMesh)
        {
            agente.isStopped = true;
            agente.ResetPath();
        }
        // "Se sienta": se hace más bajito y cambia de color
        transform.localScale = new Vector3(escalaBase.x, escalaBase.y * 0.6f, escalaBase.z);
        PintarPerro(colorSentado);
    }

    public void Venir()
    {
        EstadoActual = Estado.Buscando;
        transform.localScale = escalaBase;
        if (agente.isOnNavMesh) agente.isStopped = false;
        temporizador = 0f;
        PintarPerro(colorBuscando);
    }

    void PintarPerro(Color c)
    {
        foreach (Renderer r in renders)
        {
            if (r == null || r is LineRenderer) continue;
            Material m = r.material;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            else m.color = c;
        }
    }

    void CrearLinea()
    {
        linea = gameObject.AddComponent<LineRenderer>();
        linea.useWorldSpace = true;
        linea.widthMultiplier = grosorRuta;
        linea.numCapVertices = 2;
        linea.numCornerVertices = 2;
        linea.positionCount = 0;
        linea.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        linea.receiveShadows = false;
        Shader s = Shader.Find("Sprites/Default");
        if (s != null) linea.material = new Material(s);
        linea.startColor = colorRuta;
        linea.endColor = colorRuta;
    }

    void DibujarRuta()
    {
        if (linea == null) return;
        if (EstadoActual == Estado.Sentado || !agente.hasPath)
        {
            linea.positionCount = 0;
            return;
        }

        // Las esquinas (corners) son los puntos de giro de la ruta que encontró A*
        Vector3[] esquinas = agente.path.corners;
        linea.positionCount = esquinas.Length;
        for (int i = 0; i < esquinas.Length; i++)
            linea.SetPosition(i, esquinas[i] + Vector3.up * 0.1f);
    }

    bool TeclaQuieto()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Q);
#endif
    }

    bool TeclaVen()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    // Texto en pantalla con las órdenes y el estado del perro
    void OnGUI()
    {
        GUIStyle estilo = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold };
        estilo.normal.textColor = new Color(0.15f, 0.15f, 0.15f);

        string estado;
        if (EstadoActual == Estado.Sentado) estado = "Sentado (esperando orden)";
        else if (agente.hasPath && !agente.pathPending && agente.remainingDistance <= agente.stoppingDistance + 0.1f)
            estado = "¡Llegó contigo!";
        else estado = "Buscándote por el laberinto...";

        GUI.Label(new Rect(25, 20, 900, 40), "WASD: moverte   |   Q: ¡Quieto!   |   E: ¡Ven!", estilo);
        GUI.Label(new Rect(25, 58, 900, 40), "Perro: " + estado, estilo);
    }
}
