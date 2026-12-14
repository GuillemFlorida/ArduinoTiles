using UnityEngine;

// La flecha gris de abajo de cada carril. Gira hacia donde apunta el joystick, así
// el jugador ve en todo momento si su palanca coincide con la flecha que va a llegar.
public class Receptor : MonoBehaviour
{
    public ArduinoReceiver mando;
    public SpriteRenderer dibujo;
    public SpriteRenderer luzCarril;
    public TMPro.TMP_Text numero;

    public Sprite neutro;       // palanca en el centro
    public Sprite apuntando;    // palanca hacia un lado
    public Sprite pulsado;      // botón pulsado sin acertar
    [Tooltip("Orden izquierda, abajo, arriba, derecha")]
    public Sprite[] acierto;
    public Color[] colores;

    private float tiempoPulsado, tiempoAcierto;
    private Direccion direccionAcierto;
    private float escala = 1f;

    public void Pulsar()
    {
        tiempoPulsado = 0.11f;
        escala = 0.86f;
        if (luzCarril != null) luzCarril.color = ColorLuz(mando.DireccionActual);
    }

    public void Acertar(Direccion d)
    {
        direccionAcierto = d;
        tiempoAcierto = 0.14f;
        escala = 1.16f;
        if (luzCarril != null) luzCarril.color = ColorLuz(d);
    }

    void Update()
    {
        tiempoPulsado -= Time.deltaTime;
        tiempoAcierto -= Time.deltaTime;
        escala = Mathf.Lerp(escala, 1f, Time.deltaTime * 16f);

        Direccion d = mando.DireccionActual;
        if (tiempoAcierto > 0f)
        {
            d = direccionAcierto;
            dibujo.sprite = acierto[(int)d];
        }
        else if (d == Direccion.Ninguna) dibujo.sprite = neutro;
        else dibujo.sprite = tiempoPulsado > 0f ? pulsado : apuntando;

        Quaternion giro = Quaternion.Euler(0f, 0f, DireccionUtil.Angulo(d));
        dibujo.transform.localRotation = tiempoAcierto > 0f ? giro : Quaternion.Slerp(dibujo.transform.localRotation, giro, Time.deltaTime * 30f);
        dibujo.transform.localScale = Vector3.one * escala;

        if (luzCarril != null)
        {
            Color c = luzCarril.color;
            c.a = Mathf.MoveTowards(c.a, 0f, Time.deltaTime * 2.6f);
            luzCarril.color = c;
        }
    }

    private Color ColorLuz(Direccion d)
    {
        Color c = d == Direccion.Ninguna ? Color.white : colores[(int)d];
        c.a = 0.55f;
        return c;
    }
}
