using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Todo lo que se ve por encima del escenario mientras se juega
public class HUDJuego : MonoBehaviour
{
    [Header("Marcador")]
    public TextoGraffiti textoPuntos;
    public TextoGraffiti textoPrecision;

    [Header("Vidas (bombillas)")]
    public Image[] vidas;
    public Sprite vidaEncendida;
    public Sprite vidaApagada;
    public Sprite[] vidaRompiendose;

    [Header("Barra de la canción")]
    public RectTransform barra;
    public Image relleno;
    public RectTransform iconoProta;
    public Image imagenIconoProta;
    public Image imagenIconoRival;
    public Sprite protaNormal, protaMal;
    [Tooltip("Iconos en el mismo orden que las canciones")]
    public Sprite[] iconosRival;

    [Header("Valoración")]
    public RectTransform grupoValoracion;
    public Image imagenValoracion;
    public Sprite[] spritesValoracion;      // brutal, bien, meh, fallo
    public TextoGraffiti textoRacha;
    public TextoGraffiti textoMotivo;

    [Header("Cuenta atrás y avisos")]
    public Image imagenCuenta;
    public Sprite[] spritesCuenta;          // 3, 2, 1, dale
    public Image destelloDano;
    public CanvasGroup presentacion;
    public TextoGraffiti nombreCancion;
    public TMP_Text textoRival;

    private float tValoracion = 9f, tCuenta = 9f, tPresentacion = 9f, tDano, puntosVistos;
    private float[] tRotura = { 9f, 9f, 9f };
    private Vector2 posValoracion;

    void Awake()
    {
        posValoracion = grupoValoracion.anchoredPosition;
    }

    public void Preparar(Cancion cancion, int cuantasVidas)
    {
        for (int i = 0; i < vidas.Length; i++)
        {
            vidas[i].sprite = vidaEncendida;
            vidas[i].gameObject.SetActive(i < cuantasVidas);
            tRotura[i] = 9f;
        }
        imagenIconoProta.sprite = protaNormal;
        imagenIconoRival.sprite = iconosRival[cancion.nivel - 1];
        relleno.color = cancion.color;
        nombreCancion.Texto = cancion.nombre;
        textoRival.text = "contra " + cancion.nombreRival;
        puntosVistos = 0f;
        tPresentacion = 0f;
        tValoracion = tCuenta = 9f;
        tDano = 0f;
        textoPuntos.Texto = "0";
        textoPrecision.Texto = "--";
        grupoValoracion.gameObject.SetActive(false);
        imagenCuenta.gameObject.SetActive(false);
    }

    public void Actualizar(ResultadoPartida r)
    {
        puntosVistos = Mathf.Lerp(puntosVistos, r.puntos, Time.deltaTime * 14f);
        if (Mathf.Abs(puntosVistos - r.puntos) < 2f) puntosVistos = r.puntos;
        textoPuntos.Texto = Mathf.RoundToInt(puntosVistos).ToString("N0");
        textoPrecision.Texto = r.Juzgadas == 0 ? "--" : r.Precision.ToString("0.0") + "%";

        relleno.fillAmount = r.avance;
        float ancho = barra.rect.width;
        iconoProta.anchoredPosition = new Vector2(Mathf.Lerp(0f, ancho - 90f, r.avance), iconoProta.anchoredPosition.y);
    }

    public void MostrarCuenta(int paso)
    {
        imagenCuenta.gameObject.SetActive(true);
        imagenCuenta.sprite = spritesCuenta[paso];
        imagenCuenta.SetNativeSize();
        tCuenta = 0f;
    }

    public void MostrarValoracion(Valoracion v, int racha, string motivo)
    {
        grupoValoracion.gameObject.SetActive(true);
        imagenValoracion.sprite = spritesValoracion[(int)v];
        imagenValoracion.SetNativeSize();
        textoRacha.gameObject.SetActive(racha >= 5);
        textoRacha.Texto = "x" + racha;
        textoMotivo.Texto = motivo;
        tValoracion = 0f;
    }

    public void PerderVida(int quedan)
    {
        if (quedan >= 0 && quedan < vidas.Length) tRotura[quedan] = 0f;
        imagenIconoProta.sprite = protaMal;
        tDano = 1f;
    }

    void Update()
    {
        float dt = Time.deltaTime;

        // La valoración salta, cae un poco y se va
        tValoracion += dt;
        if (tValoracion < 1.2f)
        {
            float golpe = 1f + 0.35f * Mathf.Exp(-tValoracion * 14f) * Mathf.Cos(tValoracion * 26f);
            grupoValoracion.localScale = Vector3.one * golpe;
            float y = tValoracion < 0.5f ? Mathf.Sin(tValoracion * Mathf.PI) * 26f : 26f - (tValoracion - 0.5f) * 190f;
            grupoValoracion.anchoredPosition = posValoracion + Vector2.up * y;
            float a = Mathf.Clamp01((0.95f - tValoracion) * 4f);
            PonerAlfa(imagenValoracion, a);
            PonerAlfa(textoRacha, a);
            PonerAlfa(textoMotivo, a);
        }
        else if (grupoValoracion.gameObject.activeSelf) grupoValoracion.gameObject.SetActive(false);

        tCuenta += dt;
        if (tCuenta < 0.6f)
        {
            imagenCuenta.rectTransform.localScale = Vector3.one * (0.85f + 0.6f * Mathf.Exp(-tCuenta * 16f));
            PonerAlfa(imagenCuenta, Mathf.Clamp01((0.55f - tCuenta) * 5f));
        }
        else if (imagenCuenta.gameObject.activeSelf) imagenCuenta.gameObject.SetActive(false);

        // Cartel con el nombre de la canción: entra por la izquierda, espera y se va
        tPresentacion += dt;
        float entra = 1f - Mathf.Pow(1f - Mathf.Clamp01(tPresentacion / 0.45f), 3f);
        float sale = Mathf.Pow(Mathf.Clamp01((tPresentacion - 3.4f) / 0.4f), 2f);
        presentacion.alpha = tPresentacion < 4f ? 1f : 0f;
        ((RectTransform)presentacion.transform).anchoredPosition = new Vector2(Mathf.Lerp(-900f, 0f, entra) - 900f * sale, ((RectTransform)presentacion.transform).anchoredPosition.y);

        for (int i = 0; i < vidas.Length; i++)
        {
            if (tRotura[i] > 2f) continue;
            tRotura[i] += dt;
            int c = Mathf.FloorToInt(tRotura[i] / 0.07f);
            vidas[i].sprite = c < vidaRompiendose.Length ? vidaRompiendose[c] : vidaApagada;
            vidas[i].rectTransform.localScale = Vector3.one * (1f + 0.6f * Mathf.Exp(-tRotura[i] * 9f));
        }

        tDano = Mathf.MoveTowards(tDano, 0f, dt * 1.9f);
        destelloDano.color = new Color(1f, 0.1f, 0.22f, tDano * 0.62f);
        if (tDano <= 0f && imagenIconoProta.sprite == protaMal) imagenIconoProta.sprite = protaNormal;
    }

    private static void PonerAlfa(Graphic g, float a)
    {
        Color c = g.color;
        c.a = a;
        g.color = c;
    }
}
