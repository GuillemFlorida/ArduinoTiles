using UnityEngine;
using UnityEngine.UI;

// Animación dibujo a dibujo de un cantante. Sirve tanto para un SpriteRenderer (escenario)
// como para una Image (menús).
public class Personaje : MonoBehaviour
{
    public RelojCancion reloj;
    [Header("Dibujos")]
    public Sprite[] reposo;
    public Sprite[] izquierda;
    public Sprite[] abajo;
    public Sprite[] arriba;
    public Sprite[] derecha;
    public Sprite[] fallo;
    public Sprite[] celebrar;
    public Sprite[] caer;

    private SpriteRenderer dibujo;
    private Image imagen;
    private Sprite[] animacion;
    private float tiempo, duracionCuadro, volverEn;
    private bool seQueda;

    void Awake()
    {
        dibujo = GetComponent<SpriteRenderer>();
        imagen = GetComponent<Image>();
    }

    void OnEnable()
    {
        seQueda = false;
        animacion = null;
        if (reloj != null) reloj.AlPulso += Pulso;
        if (reposo.Length > 0) Mostrar(reposo[0]);
    }

    void OnDisable()
    {
        if (reloj != null) reloj.AlPulso -= Pulso;
    }

    public void Cantar(Direccion d, float duracion)
    {
        Sprite[] a = d == Direccion.Izquierda ? izquierda : d == Direccion.Abajo ? abajo : d == Direccion.Arriba ? arriba : derecha;
        Reproducir(a, 0.07f, Mathf.Max(0.28f, duracion), false);
    }

    public void Fallar() { Reproducir(fallo, 0.09f, 0.5f, false); }
    public void Celebrar(bool quedarse) { Reproducir(celebrar, 0.11f, 0.8f, quedarse); }
    public void Caer() { Reproducir(caer, 0.26f, 0f, true); }

    private void Reproducir(Sprite[] a, float porCuadro, float duracion, bool quedarse)
    {
        if (a == null || a.Length == 0) return;
        animacion = a;
        duracionCuadro = porCuadro;
        tiempo = 0f;
        volverEn = duracion;
        seQueda = quedarse;
        Mostrar(a[0]);
    }

    // En reposo bota una vez por golpe de la música
    private void Pulso(int pulso)
    {
        if (animacion != null && animacion != reposo) return;
        animacion = reposo;
        tiempo = 0f;
        duracionCuadro = reloj.SegundosPorPulso / 4f;
    }

    void Update()
    {
        if (animacion == null) return;
        tiempo += Time.deltaTime;

        int cuadro = Mathf.FloorToInt(tiempo / duracionCuadro);
        if (animacion == reposo)
        {
            // abajo, arriba, asentarse, quieto
            int[] orden = { 1, 2, 3, 0 };
            Mostrar(reposo[orden[Mathf.Min(cuadro, 3)]]);
            return;
        }

        Mostrar(animacion[Mathf.Min(cuadro, animacion.Length - 1)]);
        if (!seQueda && tiempo >= volverEn)
        {
            animacion = null;
            Mostrar(reposo[0]);
        }
    }

    private void Mostrar(Sprite s)
    {
        if (dibujo != null) dibujo.sprite = s;
        if (imagen != null) imagen.sprite = s;
    }
}
