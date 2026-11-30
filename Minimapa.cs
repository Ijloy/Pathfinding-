using UnityEngine;
using UnityEngine.UI;

// Crea el minimapa completo al darle Play:
//  - una cámara cenital que ve todo el laberinto,
//  - un recuadro en la esquina superior derecha de la pantalla,
//  - una leyenda con los colores de cada ícono.
// Ponlo en un objeto vacío llamado "Minimapa". No necesita nada más.
public class Minimapa : MonoBehaviour
{
    [Header("Área del laberinto")]
    public Vector2 centroMapa = Vector2.zero;
    public float anchoMapa = 23f;   // tamaño en X
    public float altoMapa = 21f;    // tamaño en Z

    [Header("Pantalla")]
    [Tooltip("Ancho del minimapa en píxeles (referencia 1920x1080)")]
    public float anchoEnPantalla = 320f;
    public Vector2 margen = new Vector2(24f, 24f);
    public Color colorFondo = new Color(0.08f, 0.09f, 0.12f, 1f);
    public Color colorMarco = new Color(0.83f, 0.63f, 0.09f, 1f); // dorado

    [Header("Jugador")]
    [Tooltip("Si lo dejas vacío, busca el objeto llamado Jugador")]
    public Transform jugador;
    public Color colorJugador = new Color(0.3f, 0.85f, 1f, 1f);

    Camera camaraMinimapa;
    RenderTexture textura;

    void Start()
    {
        int capa = IconoMinimapa.CapaMinimapa;

        // Las demás cámaras no deben ver los íconos del minimapa
        foreach (Camera c in Camera.allCameras)
            c.cullingMask &= ~(1 << capa);

        float aspecto = anchoMapa / altoMapa;
        textura = new RenderTexture(512, Mathf.RoundToInt(512f / aspecto), 16);
        textura.name = "TexturaMinimapa";

        CrearCamara(aspecto);
        CrearInterfaz(aspecto);
        PonerIconoJugador();
    }

    void CrearCamara(float aspecto)
    {
        GameObject go = new GameObject("CamaraMinimapa");
        go.transform.SetParent(transform, false);
        go.transform.position = new Vector3(centroMapa.x, 40f, centroMapa.y);
        go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        camaraMinimapa = go.AddComponent<Camera>();
        camaraMinimapa.orthographic = true;
        // Alcanza para ver todo el mapa con un pequeño borde
        camaraMinimapa.orthographicSize = Mathf.Max(altoMapa, anchoMapa / aspecto) / 2f + 0.5f;
        camaraMinimapa.clearFlags = CameraClearFlags.SolidColor;
        camaraMinimapa.backgroundColor = colorFondo;
        camaraMinimapa.cullingMask = ~0;      // ve todo, incluidos los íconos
        camaraMinimapa.targetTexture = textura;
        camaraMinimapa.depth = -10;
        camaraMinimapa.aspect = aspecto;
    }

    void CrearInterfaz(float aspecto)
    {
        // Canvas
        GameObject canvasGO = new GameObject("CanvasMinimapa");
        canvasGO.transform.SetParent(transform, false);
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        CanvasScaler escalador = canvasGO.AddComponent<CanvasScaler>();
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1920f, 1080f);
        escalador.matchWidthOrHeight = 0.5f;

        float ancho = anchoEnPantalla;
        float alto = anchoEnPantalla / aspecto;
        const float grosorMarco = 5f;

        // Marco dorado
        GameObject marco = new GameObject("Marco", typeof(RectTransform), typeof(Image));
        marco.transform.SetParent(canvasGO.transform, false);
        RectTransform rm = marco.GetComponent<RectTransform>();
        rm.anchorMin = rm.anchorMax = rm.pivot = new Vector2(1f, 1f);
        rm.anchoredPosition = new Vector2(-margen.x, -margen.y);
        rm.sizeDelta = new Vector2(ancho + grosorMarco * 2f, alto + grosorMarco * 2f);
        marco.GetComponent<Image>().color = colorMarco;

        // Imagen del mapa
        GameObject mapa = new GameObject("Mapa", typeof(RectTransform), typeof(RawImage));
        mapa.transform.SetParent(marco.transform, false);
        RectTransform rmapa = mapa.GetComponent<RectTransform>();
        rmapa.anchorMin = Vector2.zero;
        rmapa.anchorMax = Vector2.one;
        rmapa.offsetMin = new Vector2(grosorMarco, grosorMarco);
        rmapa.offsetMax = new Vector2(-grosorMarco, -grosorMarco);
        mapa.GetComponent<RawImage>().texture = textura;

        // Leyenda debajo del mapa
        GameObject leyenda = new GameObject("Leyenda", typeof(RectTransform), typeof(Text));
        leyenda.transform.SetParent(marco.transform, false);
        RectTransform rl = leyenda.GetComponent<RectTransform>();
        rl.anchorMin = new Vector2(0f, 0f);
        rl.anchorMax = new Vector2(1f, 0f);
        rl.pivot = new Vector2(0.5f, 1f);
        rl.anchoredPosition = new Vector2(0f, -6f);
        rl.sizeDelta = new Vector2(0f, 30f);

        Text texto = leyenda.GetComponent<Text>();
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.fontSize = 20;
        texto.alignment = TextAnchor.UpperCenter;
        texto.supportRichText = true;
        texto.text = "<color=#4FD2FF>Tú</color>     <color=#E0913F>Perro</color>";

        Outline sombra = leyenda.AddComponent<Outline>();
        sombra.effectColor = new Color(0f, 0f, 0f, 0.8f);
    }

    void PonerIconoJugador()
    {
        if (jugador == null)
        {
            GameObject j = GameObject.Find("Jugador");
            if (j != null) jugador = j.transform;
        }
        if (jugador == null || jugador.GetComponent<IconoMinimapa>() != null) return;

        IconoMinimapa icono = jugador.gameObject.AddComponent<IconoMinimapa>();
        icono.color = colorJugador;
        icono.forma = IconoMinimapa.Forma.Flecha;
        icono.tamano = 1.2f;
        icono.orden = 10;
    }

    void OnDestroy()
    {
        if (textura != null) textura.Release();
    }
}
