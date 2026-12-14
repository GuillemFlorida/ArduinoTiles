using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Threading;
using UnityEngine;

// Recibe por USB lo que manda el mando (Arduino) y se lo cuenta al resto del juego.
//
// Mensajes que entiende, uno por línea:
//   BTN,1 ... BTN,4   se ha pulsado el botón de ese carril
//   BTN,5             se ha pulsado la palanca del joystick (pausa / volver)
//   JOY,512,1023      posición del joystick, cada eje de 0 a 1023
//
// El puerto se lee en un hilo aparte: así el juego no se para nunca a esperar al cable
// y cada pulsación llega con la hora exacta en la que se recibió.
[DefaultExecutionOrder(-50)]
public class ArduinoReceiver : MonoBehaviour
{
    [Header("Conexión Puerto USB")]
    public string puertoCom = "COM8"; // Asegúrate de que coincida con tu puerto real
    public int baudios = 115200;
    [Tooltip("Si el puerto de arriba no existe, prueba los demás hasta encontrar el mando")]
    public bool probarOtrosPuertos = true;

    [Header("Joystick")]
    [Range(0.1f, 0.9f)] public float zonaMuerta = 0.45f;
    public bool invertirX = false;
    public bool invertirY = false;
    public bool intercambiarEjes = false;

    // ---- Eventos a los que se apunta el resto del juego ----
    public event Action<int, double> AlPulsarBoton;      // carril (0 a 3) y hora de la pulsación
    public event Action<Direccion> AlCambiarDireccion;   // el joystick apunta a otro sitio
    public event Action AlPulsarPausa;                   // palanca del joystick pulsada

    // ---- Estado que se puede consultar ----
    public bool Conectado { get { return conectado; } }
    public string PuertoActivo { get { return puertoActivo; } }
    public bool HayJoystick { get; private set; }
    public Vector2 Eje { get; private set; }
    public Direccion DireccionActual { get; private set; } = Direccion.Ninguna;

    // Reloj de precisión que se puede usar desde cualquier hilo (en segundos)
    public static double Ahora { get { return Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency; } }

    private struct Mensaje { public string texto; public double hora; }

    private const double REBOTE = 0.035;        // dos pulsaciones más juntas que esto son rebote del botón
    private const int MUESTRAS_CENTRO = 15;     // lecturas con las que se calcula el centro del joystick

    private readonly ConcurrentQueue<Mensaje> cola = new ConcurrentQueue<Mensaje>();
    private Thread hilo;
    private volatile bool salir;
    private volatile bool conectado;
    private volatile string puertoActivo = "";

    private readonly double[] ultimaPulsacion = { -1, -1, -1, -1 };
    private readonly double[] ultimaVezApuntando = { -1, -1, -1, -1 };
    private Vector2 centro = new Vector2(512f, 512f);
    private Vector2 sumaCentro;
    private int muestras;

    void OnEnable()
    {
        salir = false;
        hilo = new Thread(BucleDeLectura) { IsBackground = true, Name = "Lectura Arduino" };
        hilo.Start();
    }

    void OnDisable()
    {
        salir = true;
        if (hilo != null) hilo.Join(400);
        conectado = false;
    }

    void Update()
    {
        Mensaje m;
        while (cola.TryDequeue(out m)) RecibirLinea(m.texto, m.hora);

        if (DireccionActual != Direccion.Ninguna) ultimaVezApuntando[(int)DireccionActual] = Ahora;
    }

    // Interpreta una línea. También la llama el simulador, así que el juego
    // no distingue si la línea viene del cable o de una prueba.
    public void RecibirLinea(string linea, double hora)
    {
        string[] partes = linea.Trim().Split(',');

        if (partes[0] == "BTN" && partes.Length >= 2)
        {
            int numero;
            if (!int.TryParse(partes[1], out numero)) return;

            if (numero == 5)
            {
                if (AlPulsarPausa != null) AlPulsarPausa();
            }
            else if (numero >= 1 && numero <= 4)
            {
                int carril = numero - 1;
                if (hora - ultimaPulsacion[carril] < REBOTE) return;
                ultimaPulsacion[carril] = hora;
                if (AlPulsarBoton != null) AlPulsarBoton(carril, hora);
            }
        }
        else if (partes[0] == "JOY" && partes.Length >= 3)
        {
            int x, y;
            if (int.TryParse(partes[1], out x) && int.TryParse(partes[2], out y)) MoverJoystick(x, y);
        }
    }

    // ¿Apuntaba el joystick a esa dirección cuando se pulsó? Se perdona un pequeño margen
    // porque nadie suelta la palanca y pulsa el botón en el mismo milisegundo.
    public bool ApuntaA(Direccion direccion, double hora, double margen)
    {
        if (DireccionActual == direccion) return true;
        return ultimaVezApuntando[(int)direccion] >= hora - margen;
    }

    private void MoverJoystick(int x, int y)
    {
        Vector2 crudo = new Vector2(x, y);
        HayJoystick = true;

        // Ningún joystick barato descansa justo en 512: las primeras lecturas sirven para saber su centro real
        if (muestras < MUESTRAS_CENTRO)
        {
            if ((crudo - new Vector2(512f, 512f)).magnitude < 130f)
            {
                sumaCentro += crudo;
                muestras++;
                if (muestras == MUESTRAS_CENTRO) centro = sumaCentro / MUESTRAS_CENTRO;
            }
        }

        Vector2 eje = (crudo - centro) / 512f;
        if (intercambiarEjes) eje = new Vector2(eje.y, eje.x);
        if (invertirX) eje.x = -eje.x;
        if (invertirY) eje.y = -eje.y;
        Eje = Vector2.ClampMagnitude(eje, 1f);

        Direccion nueva = DireccionUtil.DesdeEje(Eje, zonaMuerta);
        if (nueva == DireccionActual) return;

        if (DireccionActual != Direccion.Ninguna) ultimaVezApuntando[(int)DireccionActual] = Ahora;
        DireccionActual = nueva;
        if (AlCambiarDireccion != null) AlCambiarDireccion(nueva);
    }

    // ------------------------------------------------------------------ hilo de lectura

    private void BucleDeLectura()
    {
        while (!salir)
        {
            foreach (string nombre in PuertosAProbar())
            {
                if (salir) return;
                LeerPuerto(nombre, nombre == puertoCom);
            }
            for (int i = 0; i < 10 && !salir; i++) Thread.Sleep(100); // reintenta cada segundo
        }
    }

    private List<string> PuertosAProbar()
    {
        List<string> existentes = new List<string>(SerialPort.GetPortNames());
        List<string> lista = new List<string>();
        if (existentes.Contains(puertoCom)) lista.Add(puertoCom);
        if (probarOtrosPuertos)
            foreach (string p in existentes)
                if (!lista.Contains(p)) lista.Add(p);
        return lista;
    }

    private void LeerPuerto(string nombre, bool esElElegido)
    {
        SerialPort puerto = new SerialPort(nombre, baudios) { ReadTimeout = 100, NewLine = "\n", DtrEnable = true, RtsEnable = true };
        try
        {
            puerto.Open();

            // En un puerto que no es el elegido solo nos quedamos si de verdad habla como el mando
            double limite = Ahora + 3.0;
            if (esElElegido) Conectar(nombre);

            while (!salir)
            {
                try
                {
                    string linea = puerto.ReadLine();
                    bool esDelMando = linea.StartsWith("BTN") || linea.StartsWith("JOY");
                    if (esDelMando && !conectado) Conectar(nombre);
                    if (esDelMando) cola.Enqueue(new Mensaje { texto = linea, hora = Ahora });
                }
                catch (TimeoutException)
                {
                    // No ha llegado nada en este momento, se sigue escuchando
                }
                if (!conectado && Ahora > limite) break;
            }
        }
        catch (Exception)
        {
            // Puerto ocupado o cable desenchufado: el bucle principal lo volverá a intentar
        }
        finally
        {
            conectado = false;
            puertoActivo = "";
            try { if (puerto.IsOpen) puerto.Close(); } catch (Exception) { }
        }
    }

    private void Conectar(string nombre)
    {
        puertoActivo = nombre;
        conectado = true;
        UnityEngine.Debug.Log("<color=green>Conectado a Arduino con éxito en " + nombre + "</color>");
    }
}
