using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Cambio de pantalla: se llena todo de pegatinas, se cambia lo de debajo y se despegan
public class TransicionPegatinas : MonoBehaviour
{
    public EfectosSonido sonidos;
    public Image prefabPegatina;
    public RectTransform contenedor;
    public Sprite[] pegatinas;
    public int columnas = 11, filas = 6;
    public float duracion = 0.5f;

    public bool EnCurso { get; private set; }

    private Image[] piezas;

    public void Lanzar(Action alTapar)
    {
        if (!EnCurso) StartCoroutine(Secuencia(alTapar));
    }

    private void Crear()
    {
        piezas = new Image[columnas * filas];
        Vector2 celda = new Vector2(1f / (columnas - 1), 1f / (filas - 1));
        for (int i = 0; i < piezas.Length; i++)
        {
            Image p = Instantiate(prefabPegatina, contenedor);
            RectTransform r = p.rectTransform;
            float fila = i / columnas;
            float x = (i % columnas + (fila % 2 == 0 ? 0.25f : -0.25f)) * celda.x, y = fila * celda.y;
            r.anchorMin = r.anchorMax = new Vector2(x, y);
            p.gameObject.SetActive(false);
            piezas[i] = p;
        }
    }

    private IEnumerator Secuencia(Action alTapar)
    {
        EnCurso = true;
        if (piezas == null) Crear();

        int[] orden = new int[piezas.Length];
        for (int i = 0; i < orden.Length; i++) orden[i] = i;
        for (int i = orden.Length - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            int t = orden[i]; orden[i] = orden[j]; orden[j] = t;
        }

        float reloj = 0f;
        int hechas = 0;
        while (hechas < orden.Length)
        {
            reloj += Time.deltaTime;
            int hasta = Mathf.Min(orden.Length, Mathf.CeilToInt(reloj / duracion * orden.Length));
            if (hasta > hechas) sonidos.Pegatina();
            for (; hechas < hasta; hechas++)
            {
                Image p = piezas[orden[hechas]];
                p.sprite = pegatinas[UnityEngine.Random.Range(0, pegatinas.Length)];
                p.rectTransform.anchoredPosition = UnityEngine.Random.insideUnitCircle * 26f;
                p.rectTransform.localRotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(-38f, 38f));
                p.rectTransform.localScale = Vector3.one * UnityEngine.Random.Range(0.95f, 1.15f);
                p.rectTransform.SetAsLastSibling();
                p.gameObject.SetActive(true);
            }
            yield return null;
        }

        yield return new WaitForSeconds(0.12f);
        alTapar();
        yield return new WaitForSeconds(0.12f);

        reloj = 0f;
        hechas = 0;
        while (hechas < orden.Length)
        {
            reloj += Time.deltaTime;
            int hasta = Mathf.Min(orden.Length, Mathf.CeilToInt(reloj / duracion * orden.Length));
            if (hasta > hechas) sonidos.Pegatina();
            for (; hechas < hasta; hechas++) piezas[orden[orden.Length - 1 - hechas]].gameObject.SetActive(false);
            yield return null;
        }
        EnCurso = false;
    }
}
