using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Se acabaron las vidas: todo negro, el protagonista cae y se ve hasta dónde se ha llegado
public class PantallaMuerte : MonoBehaviour
{
    public Personaje prota;
    public CanvasGroup textos;
    public TMP_Text resumen;
    public Image barra;
    public Image negro;

    public bool Lista { get { return tiempo > 1.9f; } }
    public float Tiempo { get { return tiempo; } }

    private float tiempo;

    public void Mostrar(Cancion cancion, ResultadoPartida r)
    {
        tiempo = 0f;
        textos.alpha = 0f;
        barra.fillAmount = 0f;
        avance = r.avance;
        barra.color = cancion.color;
        int aciertos = r.brutales + r.bienes + r.mehs;
        resumen.text = cancion.nombre + "  completada al " + Mathf.FloorToInt(r.avance * 100f) + " %\n" +
                       "Aciertos " + aciertos + "   Fallos " + r.fallos + "   Precisión " + r.Precision.ToString("0.0") + " %\n" +
                       "Mejor racha " + r.mejorRacha + "   Puntos " + r.puntos.ToString("N0");
        prota.Caer();
    }

    private float avance;

    void Update()
    {
        tiempo += Time.deltaTime;
        textos.alpha = Mathf.Clamp01((tiempo - 1.4f) * 3f);
        if (tiempo > 1.5f) barra.fillAmount = Mathf.MoveTowards(barra.fillAmount, avance, Time.deltaTime * 0.9f);
    }
}
