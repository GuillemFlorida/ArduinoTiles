using UnityEngine;

// Lista de opciones que se mueve con el joystick (arriba / abajo). La usan pausa, derrota y resultados.
public class MenuOpciones : MonoBehaviour
{
    public TextoGraffiti[] opciones;
    public RectTransform puntero;
    public Color elegida = Color.white;
    public Color normal = new Color(0.55f, 0.52f, 0.68f);

    public int Indice { get; private set; }

    void OnEnable()
    {
        Indice = 0;
    }

    // Devuelve true si se ha movido (para que suene)
    public bool Mover(Direccion d)
    {
        if (d != Direccion.Arriba && d != Direccion.Abajo) return false;
        Indice = (Indice + (d == Direccion.Abajo ? 1 : -1) + opciones.Length) % opciones.Length;
        return true;
    }

    void Update()
    {
        for (int i = 0; i < opciones.Length; i++)
        {
            bool si = i == Indice;
            opciones[i].color = Color.Lerp(opciones[i].color, si ? elegida : normal, Time.deltaTime * 14f);
            float e = si ? 1.12f + Mathf.Sin(Time.time * 6f) * 0.02f : 0.9f;
            opciones[i].rectTransform.localScale = Vector3.Lerp(opciones[i].rectTransform.localScale, Vector3.one * e, Time.deltaTime * 14f);
        }
        RectTransform r = opciones[Indice].rectTransform;
        Vector2 destino = r.anchoredPosition + new Vector2(-opciones[Indice].Ancho * 0.56f - 60f + Mathf.Sin(Time.time * 8f) * 8f, 0f);
        puntero.anchoredPosition = Vector2.Lerp(puntero.anchoredPosition, destino, Time.deltaTime * 18f);
    }
}
