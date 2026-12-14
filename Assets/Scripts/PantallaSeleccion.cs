using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Elegir canción: joystick arriba / abajo para moverse y cualquier botón para jugar
public class PantallaSeleccion : MonoBehaviour
{
    public Cancion[] canciones;
    public RectTransform[] carteles;
    public TextoGraffiti[] nombres;
    public TMP_Text[] detalles;
    public Image[] fondosCartel;
    public Personaje[] rivales;
    public Image fondo;
    public TextoGraffiti dificultad;
    public Image[] rayos;
    public TMP_Text record;

    public int Indice { get; private set; }
    public Cancion Elegida { get { return canciones[Indice]; } }

    private readonly Direccion[] poses = { Direccion.Derecha, Direccion.Arriba, Direccion.Izquierda, Direccion.Abajo };
    private int pose;

    void OnEnable()
    {
        for (int i = 0; i < canciones.Length; i++)
        {
            Cancion c = canciones[i];
            nombres[i].Texto = c.nombre;
            string rango = PlayerPrefs.GetString("rango_" + c.id, "");
            int seg = Mathf.RoundToInt(c.duracion);
            detalles[i].text = "contra " + c.nombreRival + "   " + (seg / 60) + ":" + (seg % 60).ToString("00") + (rango == "" ? "" : "   rango " + rango);
            carteles[i].anchoredPosition = Sitio(i) + Vector2.left * (500f + i * 260f);
        }
        Mostrar();
    }

    public bool Mover(Direccion d)
    {
        if (d != Direccion.Arriba && d != Direccion.Abajo) return false;
        Indice = (Indice + (d == Direccion.Abajo ? 1 : -1) + canciones.Length) % canciones.Length;
        Mostrar();
        return true;
    }

    private void Mostrar()
    {
        for (int i = 0; i < rivales.Length; i++) rivales[i].gameObject.SetActive(i == Indice);
        pose = (pose + 1) % poses.Length;
        rivales[Indice].Cantar(poses[pose], 0.5f);

        dificultad.Texto = Elegida.dificultad;
        for (int i = 0; i < rayos.Length; i++) rayos[i].color = i < Elegida.nivel ? Color.white : new Color(0f, 0f, 0f, 0.28f);
        int mejor = PlayerPrefs.GetInt("record_" + Elegida.id, 0);
        record.text = mejor == 0 ? "Sin récord todavía" : "Récord " + mejor.ToString("N0") + "   Precisión " + PlayerPrefs.GetFloat("precision_" + Elegida.id, 0f).ToString("0.0") + " %";
    }

    // Los tres carteles están siempre a la vista; el elegido se adelanta
    private Vector2 Sitio(int i)
    {
        return new Vector2(i == Indice ? 70f : -40f, (1 - i) * 232f);
    }

    void Update()
    {
        float k = Time.deltaTime * 11f;
        for (int i = 0; i < carteles.Length; i++)
        {
            bool si = i == Indice;
            carteles[i].anchoredPosition = Vector2.Lerp(carteles[i].anchoredPosition, Sitio(i), k);
            carteles[i].localScale = Vector3.Lerp(carteles[i].localScale, Vector3.one * (si ? 1f : 0.78f), k);
            fondosCartel[i].color = Color.Lerp(fondosCartel[i].color, si ? canciones[i].color : new Color(0.36f, 0.33f, 0.5f), k);
            nombres[i].color = Color.Lerp(nombres[i].color, si ? Color.white : new Color(0.72f, 0.7f, 0.82f), k);
            detalles[i].color = Color.Lerp(detalles[i].color, si ? new Color(0.1f, 0.07f, 0.16f) : new Color(0.79f, 0.75f, 0.92f), k);
        }
        // Fondo claro con el tono de la canción
        fondo.color = Color.Lerp(fondo.color, Color.Lerp(Elegida.color, Color.white, 0.35f), Time.deltaTime * 6f);
    }
}
