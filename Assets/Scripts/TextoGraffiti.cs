using UnityEngine;
using UnityEngine.UI;

// Texto de la interfaz escrito con el alfabeto de grafiti. Cada letra va un poco torcida,
// tiembla entre dos dibujos y puede hacer la ola.
[RequireComponent(typeof(CanvasRenderer))]
public class TextoGraffiti : MaskableGraphic
{
    public enum Alineacion { Izquierda, Centro, Derecha }

    public FuenteGraffiti fuente;
    [SerializeField] private string texto = "TEXTO";
    [Tooltip("Altura de las letras en píxeles de la interfaz")]
    public float tamano = 100f;
    public float separacion = 8f;
    public float espacio = 42f;
    public Alineacion alineacion = Alineacion.Centro;
    public float torcido = 3.5f;
    public float desnivel = 4f;
    public float ola = 0f;
    public bool tiembla = true;

    private int version;
    private float siguienteTemblor;

    public override Texture mainTexture { get { return fuente != null && fuente.atlas != null ? fuente.atlas : s_WhiteTexture; } }

    public string Texto
    {
        get { return texto; }
        set
        {
            string nuevo = value.ToUpper();
            if (nuevo == texto) return;
            texto = nuevo;
            SetVerticesDirty();
        }
    }

    public float Ancho
    {
        get
        {
            float x = 0f;
            if (fuente == null) return 0f;
            foreach (char c in texto)
            {
                int i = fuente.Buscar(c);
                x += i < 0 ? espacio : fuente.letras[i].ancho + separacion;
            }
            return Mathf.Max(0f, x - separacion) * tamano / 100f;
        }
    }

    void Update()
    {
        if (!Application.isPlaying) return;
        if (tiembla && Time.time >= siguienteTemblor)
        {
            siguienteTemblor = Time.time + 0.14f;
            version = 1 - version;
            SetVerticesDirty();
        }
        else if (ola != 0f) SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (fuente == null || string.IsNullOrEmpty(texto)) return;

        float k = tamano / 100f;
        Rect r = rectTransform.rect;
        float x = alineacion == Alineacion.Izquierda ? r.xMin : alineacion == Alineacion.Derecha ? r.xMax - Ancho : r.center.x - Ancho * 0.5f;
        float y = r.center.y;

        for (int n = 0; n < texto.Length; n++)
        {
            int i = fuente.Buscar(texto[n]);
            if (i < 0) { x += espacio * k; continue; }

            float ancho = fuente.letras[i].ancho * k;
            // Torcido fijo para cada posición: parece hecho a mano pero no cambia al redibujar
            float azar = Mathf.Sin(n * 12.9898f + texto.Length * 3.1f) * 43758.55f;
            azar = (azar - Mathf.Floor(azar)) * 2f - 1f;
            float dy = azar * desnivel * k + (ola != 0f ? Mathf.Sin(Time.time * 5f - n * 0.55f) * ola * k : 0f);
            Quaternion giro = Quaternion.Euler(0f, 0f, azar * torcido);

            Vector2 centro = new Vector2(x + ancho * 0.5f, y + dy);
            Vector2 medio = fuente.celda * 0.5f * k;
            Vector2 sube = new Vector2(0f, 18f * k);   // la letra no está en el centro exacto de su celda
            Rect uv = fuente.Uv(i, version);

            int v = vh.currentVertCount;
            Poner(vh, centro, giro, sube + new Vector2(-medio.x, -medio.y), new Vector2(uv.xMin, uv.yMin));
            Poner(vh, centro, giro, sube + new Vector2(-medio.x, medio.y), new Vector2(uv.xMin, uv.yMax));
            Poner(vh, centro, giro, sube + new Vector2(medio.x, medio.y), new Vector2(uv.xMax, uv.yMax));
            Poner(vh, centro, giro, sube + new Vector2(medio.x, -medio.y), new Vector2(uv.xMax, uv.yMin));
            vh.AddTriangle(v, v + 1, v + 2);
            vh.AddTriangle(v, v + 2, v + 3);

            x += ancho + separacion * k;
        }
    }

    private void Poner(VertexHelper vh, Vector2 centro, Quaternion giro, Vector2 esquina, Vector2 uv)
    {
        vh.AddVert((Vector3)centro + giro * esquina, color, uv);
    }
}
