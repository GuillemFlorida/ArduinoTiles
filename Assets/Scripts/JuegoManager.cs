using System;
using System.Collections.Generic;
using UnityEngine;

public enum Valoracion { Brutal, Bien, Meh, Fallo }

// Lo que ha pasado en la partida. Se rellena mientras se juega y se enseña al final.
public class ResultadoPartida
{
    public int brutales, bienes, mehs, fallos, toquesAlAire;
    public int puntos, racha, mejorRacha, vidas, totalNotas;
    public bool superada;
    public float avance;    // hasta dónde se ha llegado, de 0 a 1

    public int Juzgadas { get { return brutales + bienes + mehs + fallos; } }

    // Un BRUTAL vale 100 %, un BIEN 70 %, un MEH 35 % y un FALLO 0 %
    public float Precision
    {
        get { return Juzgadas == 0 ? 0f : 100f * (brutales + bienes * 0.7f + mehs * 0.35f) / Juzgadas; }
    }

    public string Rango
    {
        get
        {
            if (!superada) return "D";
            if (Precision >= 95f) return "S";
            if (Precision >= 85f) return "A";
            if (Precision >= 70f) return "B";
            return "C";
        }
    }
}

// Las reglas del juego: suelta las flechas, decide si una pulsación es buena y lleva vidas y puntos.
// Para acertar hacen falta las dos cosas a la vez: el botón del carril y el joystick apuntando
// hacia donde mira la flecha.
public class JuegoManager : MonoBehaviour
{
    [Header("Piezas")]
    public ArduinoReceiver mando;
    public RelojCancion reloj;
    public EfectosSonido sonidos;
    public HUDJuego hud;
    public Escenarios escenarios;

    [Header("Pista")]
    public FlechaNota prefabFlecha;
    public EfectoCuadros prefabSalpicadura;
    public Transform contenedorFlechas;
    public Transform[] salidas;         // los 4 puntos de arriba
    public Receptor[] receptores;       // las 4 flechas grises de abajo
    public Color[] coloresDireccion;

    [Header("Reglas")]
    public int vidasIniciales = 3;
    [Tooltip("Segundos de margen para cada valoración")]
    public float margenBrutal = 0.060f;
    public float margenBien = 0.110f;
    public float margenMeh = 0.160f;
    [Tooltip("Tiempo que se espera a que el joystick llegue a su sitio antes de dar la flecha por mala")]
    public float margenJoystick = 0.110f;
    [Tooltip("Tras perder una vida, segundos en los que otro fallo no quita otra (evita perder las 3 de golpe)")]
    public float proteccion = 0.35f;

    public bool Jugando { get; private set; }
    public Cancion CancionActual { get; private set; }
    public ResultadoPartida Resultado { get; private set; }

    public event Action<ResultadoPartida> AlTerminar;

    // Pulsación hecha a tiempo pero con el joystick aún en camino
    private class Pendiente { public FlechaNota flecha; public double limite; public float error; }

    private readonly List<FlechaNota> activas = new List<FlechaNota>();
    private readonly List<Pendiente> pendientes = new List<Pendiente>();
    private int siguienteNota, siguienteRival;
    private double protegidoHasta;

    void OnEnable() { mando.AlPulsarBoton += Pulsar; reloj.AlPulso += CuentaAtras; }
    void OnDisable() { mando.AlPulsarBoton -= Pulsar; reloj.AlPulso -= CuentaAtras; }

    public void Empezar(Cancion cancion)
    {
        Limpiar();
        CancionActual = cancion;
        Resultado = new ResultadoPartida { vidas = vidasIniciales, totalNotas = cancion.notas.Count };
        siguienteNota = siguienteRival = 0;
        protegidoHasta = -99;
        escenarios.Activar(cancion);
        hud.Preparar(cancion, vidasIniciales);
        Jugando = true;
        reloj.Empezar(cancion.musica, cancion.bpm, 5, false);
    }

    public void Limpiar()
    {
        Jugando = false;
        foreach (FlechaNota f in activas) if (f != null) Destroy(f.gameObject);
        activas.Clear();
        pendientes.Clear();
    }

    // 3, 2, 1, ¡DALE! en los cuatro pulsos de antes de la música
    private void CuentaAtras(int pulso)
    {
        if (!Jugando || pulso < -4 || pulso > -1) return;
        int paso = pulso + 4;
        hud.MostrarCuenta(paso);
        sonidos.Tocar(sonidos.cuenta[paso]);
    }

    void Update()
    {
        if (!Jugando || AudioListener.pause) return;
        double ahora = reloj.Tiempo;

        SoltarFlechas(ahora);
        MoverFlechas(ahora);
        RevisarPendientes();
        CantaElRival(ahora);

        Resultado.avance = Mathf.Clamp01((float)(ahora / CancionActual.duracion));
        hud.Actualizar(Resultado);

        if (Jugando && ahora >= CancionActual.duracion + 0.9) Terminar(true);
    }

    private void SoltarFlechas(double ahora)
    {
        List<NotaCancion> notas = CancionActual.notas;
        while (siguienteNota < notas.Count && notas[siguienteNota].tiempo - ahora <= CancionActual.tiempoVisible)
        {
            NotaCancion nota = notas[siguienteNota++];
            FlechaNota f = Instantiate(prefabFlecha, contenedorFlechas);
            f.Preparar(nota, salidas[nota.carril].position, receptores[nota.carril].transform.position.y, CancionActual.tiempoVisible);
            activas.Add(f);
        }
    }

    private void MoverFlechas(double ahora)
    {
        for (int i = activas.Count - 1; i >= 0; i--)
        {
            FlechaNota f = activas[i];
            f.Colocar(ahora);
            double retraso = ahora - f.Nota.tiempo;

            if (!f.Apagada && retraso > margenMeh && !EstaPendiente(f)) Fallar(f, "¡TARDE!");
            if (!Jugando) return;
            if (retraso > 0.6)
            {
                activas.RemoveAt(i);
                Destroy(f.gameObject);
            }
        }
    }

    private void CantaElRival(double ahora)
    {
        List<NotaRival> notas = CancionActual.notasRival;
        while (siguienteRival < notas.Count && notas[siguienteRival].tiempo <= ahora)
        {
            NotaRival n = notas[siguienteRival++];
            escenarios.Rival.Cantar(n.direccion, n.duracion);
        }
    }

    // ---------------------------------------------------------------- pulsaciones

    private void Pulsar(int carril, double hora)
    {
        if (!Jugando || AudioListener.pause) return;
        receptores[carril].Pulsar();

        // La pulsación pudo llegar hace unos milisegundos: se juzga con la hora en que se recibió
        double momento = reloj.Tiempo - (ArduinoReceiver.Ahora - hora);

        FlechaNota mejor = null;
        foreach (FlechaNota f in activas)
        {
            if (f.Apagada || f.Nota.carril != carril || EstaPendiente(f)) continue;
            if (Math.Abs(f.Nota.tiempo - momento) > margenMeh) continue;
            if (mejor == null || f.Nota.tiempo < mejor.Nota.tiempo) mejor = f;
        }

        if (mejor == null)
        {
            // Pulsar sin flecha no quita vida, pero no sale gratis
            if (reloj.Tiempo > 0)
            {
                Resultado.toquesAlAire++;
                Resultado.puntos = Mathf.Max(0, Resultado.puntos - 10);
            }
            sonidos.Tocar(sonidos.toqueAlAire);
            return;
        }

        float error = (float)Math.Abs(mejor.Nota.tiempo - momento);
        if (mando.ApuntaA(mejor.Nota.direccion, hora, margenJoystick)) Acertar(mejor, error);
        else pendientes.Add(new Pendiente { flecha = mejor, error = error, limite = reloj.Tiempo + margenJoystick });
    }

    private bool EstaPendiente(FlechaNota f)
    {
        foreach (Pendiente p in pendientes) if (p.flecha == f) return true;
        return false;
    }

    private void RevisarPendientes()
    {
        for (int i = pendientes.Count - 1; i >= 0; i--)
        {
            if (!Jugando) return;
            Pendiente p = pendientes[i];
            if (mando.DireccionActual == p.flecha.Nota.direccion)
            {
                pendientes.RemoveAt(i);
                Acertar(p.flecha, p.error);
            }
            else if (reloj.Tiempo > p.limite)
            {
                pendientes.RemoveAt(i);
                Fallar(p.flecha, "¡APUNTA BIEN!");
            }
        }
    }

    private void Acertar(FlechaNota f, float error)
    {
        NotaCancion nota = f.Nota;
        Valoracion v = error <= margenBrutal ? Valoracion.Brutal : error <= margenBien ? Valoracion.Bien : Valoracion.Meh;

        if (v == Valoracion.Brutal) { Resultado.brutales++; Resultado.puntos += 350; }
        if (v == Valoracion.Bien) { Resultado.bienes++; Resultado.puntos += 200; }
        if (v == Valoracion.Meh) { Resultado.mehs++; Resultado.puntos += 100; }
        Resultado.racha++;
        Resultado.mejorRacha = Mathf.Max(Resultado.mejorRacha, Resultado.racha);

        sonidos.Nota(nota.sonido);
        receptores[nota.carril].Acertar(nota.direccion);
        escenarios.Prota.Cantar(nota.direccion, nota.duracion);
        hud.MostrarValoracion(v, Resultado.racha, "");

        if (v == Valoracion.Brutal)
        {
            EfectoCuadros e = Instantiate(prefabSalpicadura, receptores[nota.carril].transform.position, Quaternion.identity, contenedorFlechas);
            e.Lanzar(coloresDireccion[(int)nota.direccion]);
        }

        activas.Remove(f);
        Destroy(f.gameObject);
    }

    private void Fallar(FlechaNota f, string motivo)
    {
        f.Apagar();
        Resultado.fallos++;
        Resultado.racha = 0;

        sonidos.Fallo();
        reloj.Hundir(0.35f);
        escenarios.Prota.Fallar();
        hud.MostrarValoracion(Valoracion.Fallo, 0, motivo);

        if (reloj.Tiempo < protegidoHasta) return;
        protegidoHasta = reloj.Tiempo + proteccion;

        Resultado.vidas--;
        sonidos.Tocar(sonidos.bombilla);
        hud.PerderVida(Resultado.vidas);
        escenarios.Temblar(0.35f);
        if (Resultado.vidas <= 0) Terminar(false);
    }

    private void Terminar(bool superada)
    {
        Jugando = false;
        Resultado.superada = superada;
        if (superada) Resultado.avance = 1f;
        else reloj.Parar();
        if (AlTerminar != null) AlTerminar(Resultado);
    }
}
