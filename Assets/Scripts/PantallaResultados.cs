using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Recuento final: aciertos, errores, precisión y rango
public class PantallaResultados : MonoBehaviour
{
    public EfectosSonido sonidos;
    public TextoGraffiti titulo;
    public TMP_Text subtitulo;
    public Image fondo;
    public Personaje prota;
    [Tooltip("brutales, bienes, mehs, fallos, mejor racha, precisión, puntos")]
    public TextoGraffiti[] valores;
    public TextoGraffiti rango;
    public TextoGraffiti textoRecord;
    public Image[] vidas;
    public Sprite vidaEncendida, vidaApagada;
    public Color[] coloresRango;            // S, A, B, C, D

    public bool Terminado { get; private set; }

    public void Mostrar(Cancion cancion, ResultadoPartida r, bool esRecord)
    {
        StopAllCoroutines();
        StartCoroutine(Recuento(cancion, r, esRecord));
    }

    private IEnumerator Recuento(Cancion cancion, ResultadoPartida r, bool esRecord)
    {
        Terminado = false;
        titulo.Texto = r.vidas == 3 && r.fallos == 0 ? "¡PERFECTO!" : "¡SUPERADA!";
        subtitulo.text = cancion.nombre + "  contra " + cancion.nombreRival + "  (" + cancion.dificultad.ToLower() + ")";
        rango.gameObject.SetActive(false);
        textoRecord.Texto = "";
        foreach (TextoGraffiti v in valores) v.Texto = "";
        for (int i = 0; i < vidas.Length; i++) vidas[i].sprite = i < r.vidas ? vidaEncendida : vidaApagada;
        fondo.color = Color.Lerp(cancion.color, Color.white, 0.35f);
        yield return new WaitForSeconds(0.9f);

        yield return Contar(0, r.brutales, "");
        yield return Contar(1, r.bienes, "");
        yield return Contar(2, r.mehs, "");
        yield return Contar(3, r.fallos, "");
        yield return Contar(4, r.mejorRacha, "");
        yield return Contar(5, Mathf.RoundToInt(r.Precision), "%");
        yield return Contar(6, r.puntos, "");
        yield return new WaitForSeconds(0.25f);

        // El rango cae como un sello
        int n = "SABCD".IndexOf(r.Rango[0]);
        rango.gameObject.SetActive(true);
        rango.Texto = r.Rango;
        rango.color = coloresRango[n];
        sonidos.Tocar(sonidos.sello);
        prota.Celebrar(true);
        for (float t = 0f; t < 0.3f; t += Time.deltaTime)
        {
            rango.rectTransform.localScale = Vector3.one * Mathf.Lerp(3f, 1f, Mathf.Pow(t / 0.3f, 0.4f));
            yield return null;
        }
        rango.rectTransform.localScale = Vector3.one;
        sonidos.Tocar(sonidos.victoria);
        if (esRecord) textoRecord.Texto = "¡Nuevo récord!";
        Terminado = true;
    }

    private IEnumerator Contar(int fila, int total, string sufijo)
    {
        float dura = Mathf.Clamp(total * 0.02f, 0.1f, 0.4f);
        int visto = -1;
        float suena = 0f;
        for (float t = 0f; t < dura; t += Time.deltaTime)
        {
            int v = Mathf.RoundToInt(total * t / dura);
            if (v != visto && Time.time > suena)
            {
                sonidos.Tocar(sonidos.contar);
                suena = Time.time + 0.045f;
            }
            visto = v;
            valores[fila].Texto = v.ToString("N0") + sufijo;
            yield return null;
        }
        valores[fila].Texto = total.ToString("N0") + sufijo;
        sonidos.Tocar(sonidos.mover);
        yield return new WaitForSeconds(0.07f);
    }
}
