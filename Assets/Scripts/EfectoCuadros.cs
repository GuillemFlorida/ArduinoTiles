using UnityEngine;

// Efecto de usar y tirar: pasa sus dibujos una vez y desaparece (la mancha de pintura al acertar)
public class EfectoCuadros : MonoBehaviour
{
    public SpriteRenderer dibujo;
    public Sprite[] cuadros;
    public float fps = 24f;
    [Tooltip("Cuántos dibujos tiene cada variante; se elige una al azar")]
    public int cuadrosPorVariante = 5;

    private float tiempo;
    private int variante;

    public void Lanzar(Color color)
    {
        dibujo.color = color;
        variante = Random.Range(0, cuadros.Length / cuadrosPorVariante);
        transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        dibujo.sprite = cuadros[variante * cuadrosPorVariante];
    }

    void Update()
    {
        tiempo += Time.deltaTime;
        int i = Mathf.FloorToInt(tiempo * fps);
        if (i >= cuadrosPorVariante) Destroy(gameObject);
        else dibujo.sprite = cuadros[variante * cuadrosPorVariante + i];
    }
}
