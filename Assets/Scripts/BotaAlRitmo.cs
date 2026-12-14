using UnityEngine;

// Hace que cualquier cosa (altavoces, público, logo, iconos) dé un bote con cada golpe de la música
public class BotaAlRitmo : MonoBehaviour
{
    public RelojCancion reloj;
    public int cadaPulsos = 1;
    public int empezandoEn = 0;
    public Vector2 estiron = new Vector2(0.03f, 0.05f);
    public float salto = 0f;
    public float giro = 0f;
    public float vuelta = 7f;
    [Tooltip("Opcional: dibujos que se pasan en cada golpe (el altavoz que empuja)")]
    public Sprite[] cuadros;

    private Vector3 escalaBase, posicionBase;
    private Quaternion giroBase;
    private float golpe, signo = 1f, tiempo = 9f;
    private SpriteRenderer dibujo;

    void Awake()
    {
        escalaBase = transform.localScale;
        posicionBase = transform.localPosition;
        giroBase = transform.localRotation;
        dibujo = GetComponent<SpriteRenderer>();
    }

    void OnEnable() { reloj.AlPulso += Pulso; }
    void OnDisable() { reloj.AlPulso -= Pulso; }

    private void Pulso(int pulso)
    {
        if (((pulso % cadaPulsos) + cadaPulsos) % cadaPulsos != empezandoEn) return;
        golpe = 1f;
        signo = -signo;
        tiempo = 0f;
    }

    void Update()
    {
        golpe = Mathf.Lerp(golpe, 0f, Time.deltaTime * vuelta);
        transform.localScale = Vector3.Scale(escalaBase, new Vector3(1f + estiron.x * golpe, 1f + estiron.y * golpe, 1f));
        if (salto != 0f) transform.localPosition = posicionBase + Vector3.up * salto * golpe;
        if (giro != 0f) transform.localRotation = giroBase * Quaternion.Euler(0f, 0f, giro * golpe * signo);

        if (cuadros != null && cuadros.Length > 0 && dibujo != null)
        {
            tiempo += Time.deltaTime;
            int i = Mathf.FloorToInt(tiempo / 0.055f);
            dibujo.sprite = i < 3 ? cuadros[i + 1] : cuadros[0];
        }
    }
}
