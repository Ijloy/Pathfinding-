using UnityEngine;

// Dibuja un ícono de color sobre este objeto que solo se ve en el minimapa.
// Úsalo en el jugador (flecha) y en el perro (círculo naranja).
public class IconoMinimapa : MonoBehaviour
{
    public enum Forma { Circulo, Flecha }

    public Color color = Color.yellow;
    public Forma forma = Forma.Circulo;
    [Tooltip("Tamaño del ícono en unidades del mapa")]
    public float tamano = 0.6f;
    [Tooltip("Los íconos con número mayor se dibujan encima")]
    public int orden = 0;
    public bool parpadear = false;

    // Capa reservada para los íconos: la cámara principal no la ve
    public const int CapaMinimapa = 31;
    // Altura a la que flotan los íconos (por encima de las paredes)
    public const float AlturaIcono = 6f;

    GameObject icono;
    SpriteRenderer render;

    static Sprite spriteCirculo;
    static Sprite spriteFlecha;

    // Se crea en Start para respetar los valores asignados al agregarlo por código
    void Start()
    {
        icono = new GameObject("Icono_" + name);
        icono.layer = CapaMinimapa;
        render = icono.AddComponent<SpriteRenderer>();
        render.sprite = forma == Forma.Flecha ? ObtenerFlecha() : ObtenerCirculo();
        render.color = color;
        render.sortingOrder = orden;
        icono.transform.localScale = Vector3.one * tamano;
        Actualizar();
    }

    void LateUpdate()
    {
        if (icono == null) return;
        Actualizar();

        if (parpadear)
        {
            Color c = color;
            c.a = 0.45f + 0.55f * Mathf.Abs(Mathf.Sin(Time.time * 5f));
            render.color = c;
        }
    }

    void Actualizar()
    {
        Vector3 p = transform.position;
        icono.transform.position = new Vector3(p.x, AlturaIcono, p.z);

        // Acostado mirando hacia arriba; la flecha gira con el objeto
        float giro = forma == Forma.Flecha ? transform.eulerAngles.y : 0f;
        icono.transform.rotation = Quaternion.Euler(90f, giro, 0f);
    }

    void OnEnable()  { if (icono != null) icono.SetActive(true); }
    void OnDisable() { if (icono != null) icono.SetActive(false); }
    void OnDestroy() { if (icono != null) Destroy(icono); }

    // ---------- Sprites generados por código (no necesitas imágenes) ----------

    static Sprite ObtenerCirculo()
    {
        if (spriteCirculo != null) return spriteCirculo;

        const int n = 64;
        Texture2D tex = NuevaTextura(n);
        float radio = n / 2f - 1f;
        Vector2 centro = new Vector2(n / 2f - 0.5f, n / 2f - 0.5f);

        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float d = Vector2.Distance(new Vector2(x, y), centro);
            float a = Mathf.Clamp01(radio - d);          // borde suave
            bool borde = d > radio - 7f;                  // aro oscuro alrededor
            Color c = borde ? new Color(0.15f, 0.15f, 0.15f, a) : new Color(1f, 1f, 1f, a);
            tex.SetPixel(x, y, c);
        }
        tex.Apply();

        spriteCirculo = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return spriteCirculo;
    }

    static Sprite ObtenerFlecha()
    {
        if (spriteFlecha != null) return spriteFlecha;

        const int n = 64;
        Texture2D tex = NuevaTextura(n);

        // Triángulo que apunta hacia arriba (+Y = hacia donde mira el objeto)
        Vector2 a = new Vector2(n / 2f, n - 2f);
        Vector2 b = new Vector2(4f, 4f);
        Vector2 c = new Vector2(n - 4f, 4f);

        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
            tex.SetPixel(x, y, DentroTriangulo(p, a, b, c) ? Color.white : Color.clear);
        }
        tex.Apply();

        spriteFlecha = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return spriteFlecha;
    }

    static Texture2D NuevaTextura(int n)
    {
        Texture2D tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        return tex;
    }

    static bool DentroTriangulo(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
    {
        float d1 = Signo(p, a, b), d2 = Signo(p, b, c), d3 = Signo(p, c, a);
        bool neg = d1 < 0 || d2 < 0 || d3 < 0;
        bool pos = d1 > 0 || d2 > 0 || d3 > 0;
        return !(neg && pos);
    }

    static float Signo(Vector2 p1, Vector2 p2, Vector2 p3)
    {
        return (p1.x - p3.x) * (p2.y - p3.y) - (p2.x - p3.x) * (p1.y - p3.y);
    }
}
