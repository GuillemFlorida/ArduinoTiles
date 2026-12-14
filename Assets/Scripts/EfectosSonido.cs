using UnityEngine;

// Todos los sonidos que no son música. Uno por hueco, se asignan en el Inspector.
public class EfectosSonido : MonoBehaviour
{
    public AudioSource fuente;          // efectos
    public AudioSource fuenteNotas;     // las notas que canta el jugador al acertar

    public AudioClip mover, aceptar, atras;
    [Tooltip("3, 2, 1, ¡dale!")] public AudioClip[] cuenta;
    public AudioClip[] fallos;
    public AudioClip bombilla, toqueAlAire, muerte, contar, sello, victoria;
    public AudioClip[] pegatinas;

    private int ultimoFallo;

    public void Tocar(AudioClip clip, float volumen = 1f)
    {
        if (clip != null) fuente.PlayOneShot(clip, volumen);
    }

    public void Nota(AudioClip clip)
    {
        if (clip != null) fuenteNotas.PlayOneShot(clip);
    }

    public void Fallo()
    {
        ultimoFallo = (ultimoFallo + Random.Range(1, fallos.Length)) % fallos.Length;   // nunca el mismo dos veces seguidas
        Tocar(fallos[ultimoFallo]);
    }

    public void Pegatina()
    {
        Tocar(pegatinas[Random.Range(0, pegatinas.Length)], Random.Range(0.6f, 1f));
    }
}
