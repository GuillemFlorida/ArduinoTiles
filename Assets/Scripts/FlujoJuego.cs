using UnityEngine;

// Lleva el juego de una pantalla a otra. Todo se maneja con el mando:
// joystick para elegir, cualquiera de los cuatro botones para aceptar
// y la palanca pulsada para pausar o volver.
public class FlujoJuego : MonoBehaviour
{
    public enum Pantalla { Titulo, Seleccion, ComoJugar, Juego, Pausa, Muerte, Resultados }

    [Header("Piezas")]
    public ArduinoReceiver mando;
    public JuegoManager juego;
    public RelojCancion reloj;
    public EfectosSonido sonidos;
    public Escenarios escenarios;
    public TransicionPegatinas transicion;

    [Header("Pantallas")]
    public GameObject titulo;
    public GameObject mundoTitulo;
    public PantallaSeleccion seleccion;
    public GameObject comoJugar;
    public GameObject hud;
    public GameObject pausa;
    public MenuOpciones menuPausa;
    public PantallaMuerte muerte;
    public MenuOpciones menuMuerte;
    public PantallaResultados resultados;
    public MenuOpciones menuResultados;

    [Header("Música de menús")]
    public AudioClip musicaMenu;
    public float bpmMenu = 102f;
    public AudioClip musicaDerrota;
    public float bpmDerrota = 72f;

    public Pantalla Actual { get; private set; }

    private bool yaExplicado;
    private bool suenaDerrota;

    void OnEnable()
    {
        mando.AlPulsarBoton += Boton;
        mando.AlCambiarDireccion += Palanca;
        mando.AlPulsarPausa += BotonPausa;
        juego.AlTerminar += FinDePartida;
    }

    void OnDisable()
    {
        mando.AlPulsarBoton -= Boton;
        mando.AlCambiarDireccion -= Palanca;
        mando.AlPulsarPausa -= BotonPausa;
        juego.AlTerminar -= FinDePartida;
        AudioListener.pause = false;
    }

    void Start()
    {
        sonidos.fuente.ignoreListenerPause = true;
        reloj.Empezar(musicaMenu, bpmMenu, 0, true);
        Cambiar(Pantalla.Titulo);
    }

    void Update()
    {
        // La música triste espera a que el protagonista haya terminado de caer
        if (Actual == Pantalla.Muerte && !suenaDerrota && muerte.Tiempo > 1.5f)
        {
            suenaDerrota = true;
            reloj.Empezar(musicaDerrota, bpmDerrota, 0, true);
        }
    }

    private void Cambiar(Pantalla p)
    {
        Actual = p;
        bool jugando = p == Pantalla.Juego || p == Pantalla.Pausa;
        titulo.SetActive(p == Pantalla.Titulo);
        mundoTitulo.SetActive(p == Pantalla.Titulo);
        seleccion.gameObject.SetActive(p == Pantalla.Seleccion);
        comoJugar.SetActive(p == Pantalla.ComoJugar);
        hud.SetActive(jugando);
        pausa.SetActive(p == Pantalla.Pausa);
        muerte.gameObject.SetActive(p == Pantalla.Muerte);
        resultados.gameObject.SetActive(p == Pantalla.Resultados);
        if (!jugando) escenarios.Ocultar();
    }

    // ------------------------------------------------------------------ mando

    private void Boton(int carril, double hora)
    {
        if (transicion.EnCurso) return;

        switch (Actual)
        {
            case Pantalla.Titulo:
                sonidos.Tocar(sonidos.aceptar);
                transicion.Lanzar(() => Cambiar(Pantalla.Seleccion));
                break;

            case Pantalla.Seleccion:
                sonidos.Tocar(sonidos.aceptar);
                if (yaExplicado) transicion.Lanzar(Jugar);
                else transicion.Lanzar(() => Cambiar(Pantalla.ComoJugar));
                yaExplicado = true;
                break;

            case Pantalla.ComoJugar:
                sonidos.Tocar(sonidos.aceptar);
                transicion.Lanzar(Jugar);
                break;

            case Pantalla.Pausa:
                sonidos.Tocar(sonidos.aceptar);
                bool seguir = menuPausa.Indice == 0;
                if (seguir)
                {
                    AudioListener.pause = false;
                    Cambiar(Pantalla.Juego);
                }
                else transicion.Lanzar(VolverAlMenu);
                break;

            case Pantalla.Muerte:
                if (!muerte.Lista) return;
                sonidos.Tocar(sonidos.aceptar);
                if (menuMuerte.Indice == 0) transicion.Lanzar(Jugar);
                else transicion.Lanzar(VolverAlMenu);
                break;

            case Pantalla.Resultados:
                if (!resultados.Terminado) return;
                sonidos.Tocar(sonidos.aceptar);
                if (menuResultados.Indice == 0) transicion.Lanzar(VolverAlMenu);
                else transicion.Lanzar(Jugar);
                break;
        }
    }

    private void Palanca(Direccion d)
    {
        if (transicion.EnCurso) return;
        bool movido = false;
        if (Actual == Pantalla.Seleccion) movido = seleccion.Mover(d);
        if (Actual == Pantalla.Pausa) movido = menuPausa.Mover(d);
        if (Actual == Pantalla.Muerte && muerte.Lista) movido = menuMuerte.Mover(d);
        if (Actual == Pantalla.Resultados && resultados.Terminado) movido = menuResultados.Mover(d);
        if (movido) sonidos.Tocar(sonidos.mover);
    }

    private void BotonPausa()
    {
        if (transicion.EnCurso) return;
        if (Actual == Pantalla.Juego && juego.Jugando)
        {
            AudioListener.pause = true;
            sonidos.Tocar(sonidos.atras);
            Cambiar(Pantalla.Pausa);
        }
        else if (Actual == Pantalla.Pausa)
        {
            AudioListener.pause = false;
            sonidos.Tocar(sonidos.aceptar);
            Cambiar(Pantalla.Juego);
        }
        else if (Actual == Pantalla.Seleccion || Actual == Pantalla.ComoJugar)
        {
            sonidos.Tocar(sonidos.atras);
            Pantalla vuelta = Actual == Pantalla.Seleccion ? Pantalla.Titulo : Pantalla.Seleccion;
            transicion.Lanzar(() => Cambiar(vuelta));
        }
    }

    // ------------------------------------------------------------------ partida

    private void Jugar()
    {
        AudioListener.pause = false;
        Cambiar(Pantalla.Juego);
        juego.Empezar(seleccion.Elegida);
    }

    private void VolverAlMenu()
    {
        AudioListener.pause = false;
        juego.Limpiar();
        reloj.Empezar(musicaMenu, bpmMenu, 0, true);
        Cambiar(Pantalla.Seleccion);
    }

    private void FinDePartida(ResultadoPartida r)
    {
        if (r.superada)
        {
            bool record = Guardar(r);
            escenarios.Prota.Celebrar(true);
            transicion.Lanzar(() =>
            {
                juego.Limpiar();
                reloj.Empezar(musicaMenu, bpmMenu, 0, true);
                Cambiar(Pantalla.Resultados);
                resultados.Mostrar(juego.CancionActual, r, record);
            });
        }
        else
        {
            juego.Limpiar();
            suenaDerrota = false;
            sonidos.Tocar(sonidos.muerte);
            Cambiar(Pantalla.Muerte);
            muerte.Mostrar(juego.CancionActual, r);
        }
    }

    // Guarda el récord de cada canción en el ordenador
    private bool Guardar(ResultadoPartida r)
    {
        string id = juego.CancionActual.id;
        if (r.puntos <= PlayerPrefs.GetInt("record_" + id, 0)) return false;
        PlayerPrefs.SetInt("record_" + id, r.puntos);
        PlayerPrefs.SetFloat("precision_" + id, r.Precision);
        PlayerPrefs.SetString("rango_" + id, r.Rango);
        PlayerPrefs.Save();
        return true;
    }
}
