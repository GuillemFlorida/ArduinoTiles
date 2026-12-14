using System;
using UnityEngine;

// Lleva el tiempo de la música. Todo lo que se mueve al ritmo mira este reloj,
// porque Time.time se desajusta del audio a los pocos segundos.
// Se ejecuta el primero de cada frame; luego va el mando y por último las reglas. Así, si el ordenador
// da un tirón, una pulsación que ya había llegado se juzga antes de dar su flecha por perdida.
[DefaultExecutionOrder(-100)]
public class RelojCancion : MonoBehaviour
{
    public AudioSource musica;
    [Tooltip("Si las flechas se notan adelantadas o atrasadas respecto al sonido, se corrige aquí (segundos)")]
    public float desfase = 0f;

    public double Tiempo { get; private set; }
    public float Bpm { get; private set; } = 100f;
    public bool EnMarcha { get; private set; }
    public float SegundosPorPulso { get { return 60f / Bpm; } }

    public event Action<int> AlPulso;   // salta en cada golpe de la música (negativo en la cuenta atrás)

    private double inicio;
    private int ultimoPulso;
    private float volumenNormal = 1f;

    void Awake()
    {
        volumenNormal = musica.volume;
    }

    public void Empezar(AudioClip clip, float bpm, int pulsosDeEspera, bool enBucle)
    {
        Bpm = bpm;
        musica.Stop();
        musica.clip = clip;
        musica.loop = enBucle;
        musica.pitch = 1f;
        musica.volume = volumenNormal;
        inicio = AudioSettings.dspTime + 0.1 + pulsosDeEspera * SegundosPorPulso;
        musica.PlayScheduled(inicio);
        Tiempo = AudioSettings.dspTime - inicio;
        ultimoPulso = int.MinValue;
        EnMarcha = true;
    }

    public void Parar()
    {
        EnMarcha = false;
        musica.Stop();
    }

    // Baja la música un momento (al fallar) y la deja volver sola
    public void Hundir(float cuanto)
    {
        musica.volume = volumenNormal * cuanto;
    }

    void Update()
    {
        if (!EnMarcha || AudioListener.pause) return;

        // dspTime avanza a saltos: se usa el tiempo de los frames y se corrige poco a poco hacia él
        double real = AudioSettings.dspTime - inicio - desfase;
        Tiempo += Time.deltaTime;
        double error = real - Tiempo;
        if (Math.Abs(error) > 0.06) Tiempo = real;
        else Tiempo += error * 0.1;

        musica.volume = Mathf.MoveTowards(musica.volume, volumenNormal, Time.deltaTime * 1.6f);

        int pulso = (int)Math.Floor(Tiempo / SegundosPorPulso);
        if (pulso != ultimoPulso)
        {
            ultimoPulso = pulso;
            if (AlPulso != null) AlPulso(pulso);
        }
    }
}
