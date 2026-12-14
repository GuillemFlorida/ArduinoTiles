using UnityEngine;
using UnityEngine.InputSystem;

// Hace de Arduino cuando no hay mando: escribe las mismas líneas de texto que mandaría el cable
// ("BTN,2", "JOY,1023,512") y se las pasa al ArduinoReceiver.
// En el juego final se deja en Apagado.
[DefaultExecutionOrder(-60)]
public class SimuladorArduino : MonoBehaviour
{
    public enum Modo { Apagado, Teclado, Automatico }

    public Modo modo = Modo.Apagado;
    public ArduinoReceiver receptor;
    public JuegoManager juego;

    [Header("Jugador automático")]
    [Tooltip("Error medio al pulsar, en segundos. Con 0 juega perfecto")]
    public float imprecision = 0.028f;
    [Tooltip("Probabilidad de apuntar mal una flecha")]
    [Range(0f, 1f)] public float probabilidadDeFallo = 0f;
    [Tooltip("Cuánto tarda la palanca en ir de un lado a otro")]
    public float velocidadPalanca = 14f;

    private Vector2 palanca;
    private int siguiente;
    private float errorActual;
    private bool fallaEsta;

    void Update()
    {
        if (modo == Modo.Teclado) ConTeclado();
        if (modo == Modo.Automatico) JugarSolo();
    }

    // Palanca: flechas o WASD. Botones: 1 2 3 4 o H J K L. Pausa: Escape.
    private void ConTeclado()
    {
        Keyboard t = Keyboard.current;
        if (t == null) return;

        Vector2 objetivo = Vector2.zero;
        if (t.leftArrowKey.isPressed || t.aKey.isPressed) objetivo = Vector2.left;
        if (t.rightArrowKey.isPressed || t.dKey.isPressed) objetivo = Vector2.right;
        if (t.upArrowKey.isPressed || t.wKey.isPressed) objetivo = Vector2.up;
        if (t.downArrowKey.isPressed || t.sKey.isPressed) objetivo = Vector2.down;
        palanca = objetivo;
        EnviarPalanca();

        if (t.digit1Key.wasPressedThisFrame || t.hKey.wasPressedThisFrame) Enviar("BTN,1");
        if (t.digit2Key.wasPressedThisFrame || t.jKey.wasPressedThisFrame) Enviar("BTN,2");
        if (t.digit3Key.wasPressedThisFrame || t.kKey.wasPressedThisFrame) Enviar("BTN,3");
        if (t.digit4Key.wasPressedThisFrame || t.lKey.wasPressedThisFrame) Enviar("BTN,4");
        if (t.escapeKey.wasPressedThisFrame) Enviar("BTN,5");
    }

    private void JugarSolo()
    {
        if (juego == null || !juego.Jugando)
        {
            siguiente = 0;
            NuevoError();
            return;
        }

        var notas = juego.CancionActual.notas;
        double ahora = juego.reloj.Tiempo;
        if (siguiente >= notas.Count)
        {
            palanca = Vector2.MoveTowards(palanca, Vector2.zero, velocidadPalanca * Time.deltaTime);
            EnviarPalanca();
            return;
        }

        // Mueve la palanca hacia la próxima flecha en cuanto ha terminado con la anterior
        Direccion d = notas[siguiente].direccion;
        if (fallaEsta) d = (Direccion)(((int)d + 1) % 4);
        if (notas[siguiente].tiempo - ahora < 0.45) palanca = Vector2.MoveTowards(palanca, DireccionUtil.Vector(d), velocidadPalanca * Time.deltaTime);
        EnviarPalanca();

        while (siguiente < notas.Count && ahora >= notas[siguiente].tiempo + errorActual)
        {
            Enviar("BTN," + (notas[siguiente].carril + 1));
            siguiente++;
            NuevoError();
        }
    }

    private void NuevoError()
    {
        errorActual = (Random.value + Random.value + Random.value - 1.5f) * 2f * imprecision;
        fallaEsta = Random.value < probabilidadDeFallo;
    }

    private void EnviarPalanca()
    {
        Enviar("JOY," + Mathf.RoundToInt(512f + palanca.x * 511f) + "," + Mathf.RoundToInt(512f + palanca.y * 511f));
    }

    public void Enviar(string linea)
    {
        receptor.RecibirLinea(linea, ArduinoReceiver.Ahora);
    }
}
