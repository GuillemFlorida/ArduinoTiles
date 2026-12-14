using UnityEngine;

// Un fondo con su rival para cada canción, el protagonista, y el movimiento de cámara al ritmo
public class Escenarios : MonoBehaviour
{
    [System.Serializable]
    public class Escenario
    {
        public Cancion cancion;
        public GameObject raiz;
        public Personaje rival;
    }

    public RelojCancion reloj;
    public Escenario[] escenarios;
    public Personaje prota;
    public GameObject comun;            // altavoces, público, protagonista
    public Transform mundo;             // lo que se acerca con cada golpe
    public Transform pista;             // la pista se acerca menos, para no marear
    public SpriteRenderer[] focos;
    public float zoomMundo = 0.028f;
    public float zoomPista = 0.012f;

    public Personaje Rival { get; private set; }
    public Personaje Prota { get { return prota; } }

    private float zoom, temblor;
    private int colorFoco;
    private Color[] coloresFoco = { new Color(1f, .45f, .75f), new Color(.35f, .9f, 1f), new Color(1f, .85f, .35f), new Color(.6f, 1f, .5f) };

    void OnEnable() { reloj.AlPulso += Pulso; }
    void OnDisable() { reloj.AlPulso -= Pulso; }

    public void Activar(Cancion cancion)
    {
        comun.SetActive(true);
        pista.gameObject.SetActive(true);
        foreach (Escenario e in escenarios)
        {
            e.raiz.SetActive(e.cancion == cancion);
            if (e.cancion == cancion) Rival = e.rival;
        }
    }

    public void Ocultar()
    {
        comun.SetActive(false);
        pista.gameObject.SetActive(false);
        foreach (Escenario e in escenarios) e.raiz.SetActive(false);
    }

    public void Temblar(float fuerza) { temblor = fuerza; }

    private void Pulso(int pulso)
    {
        int resto = ((pulso % 4) + 4) % 4;
        zoom = resto == 0 ? 1f : Mathf.Max(zoom, 0.3f);
        if (resto % 2 == 0) colorFoco++;
    }

    void Update()
    {
        zoom = Mathf.Lerp(zoom, 0f, Time.deltaTime * 5f);
        temblor = Mathf.MoveTowards(temblor, 0f, Time.deltaTime * 0.9f);
        Vector3 sacudida = new Vector3(Mathf.PerlinNoise(Time.time * 24f, 0f) - 0.5f, Mathf.PerlinNoise(0f, Time.time * 24f) - 0.5f, 0f) * temblor;

        mundo.localScale = Vector3.one * (1f + zoom * zoomMundo);
        mundo.localPosition = sacudida;
        pista.localScale = Vector3.one * (1f + zoom * zoomPista);
        pista.localPosition = sacudida * 0.4f;

        for (int i = 0; i < focos.Length; i++)
        {
            Color c = coloresFoco[(colorFoco + i) % coloresFoco.Length];
            c.a = 0.16f + zoom * 0.2f;
            focos[i].color = Color.Lerp(focos[i].color, c, Time.deltaTime * 10f);
            focos[i].transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 0.8f + i * 1.7f) * 9f + (i % 2 == 0 ? 12f : -12f));
        }
    }
}
