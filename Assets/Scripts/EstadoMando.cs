using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Dibujo del mando que copia lo que hace el de verdad. Sirve para comprobar de un vistazo
// que los cables están bien: si mueves la palanca o pulsas un botón, aquí se ve.
public class EstadoMando : MonoBehaviour
{
    public ArduinoReceiver mando;
    public SimuladorArduino simulador;
    public RectTransform palanca;
    public float recorrido = 26f;
    public Image[] botones;
    public Sprite botonSuelto, botonPulsado;
    public TMP_Text texto;

    private readonly float[] pulsado = new float[4];

    void OnEnable() { mando.AlPulsarBoton += Pulsar; }
    void OnDisable() { mando.AlPulsarBoton -= Pulsar; }

    private void Pulsar(int carril, double hora) { pulsado[carril] = 0.18f; }

    void Update()
    {
        palanca.anchoredPosition = Vector2.Lerp(palanca.anchoredPosition, mando.Eje * recorrido, Time.deltaTime * 25f);
        for (int i = 0; i < botones.Length; i++)
        {
            pulsado[i] -= Time.deltaTime;
            botones[i].sprite = pulsado[i] > 0f ? botonPulsado : botonSuelto;
        }

        if (simulador.modo == SimuladorArduino.Modo.Teclado) texto.text = "Modo prueba: teclado";
        else if (simulador.modo == SimuladorArduino.Modo.Automatico) texto.text = "Modo prueba: mando simulado";
        else if (!mando.Conectado) texto.text = "Buscando el mando" + new string('.', 1 + (int)(Time.time * 2f) % 3);
        else if (!mando.HayJoystick) texto.text = "Mando en " + mando.PuertoActivo + ", sin señal del joystick";
        else texto.text = "Mando conectado en " + mando.PuertoActivo;
    }
}
