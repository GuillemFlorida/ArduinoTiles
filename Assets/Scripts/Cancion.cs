using System;
using System.Collections.Generic;
using UnityEngine;

// Una flecha de la canción: cuándo hay que pulsarla, en qué carril cae,
// hacia dónde apunta y qué nota suena al acertarla.
[Serializable]
public class NotaCancion
{
    public float tiempo;
    public int carril;
    public Direccion direccion;
    public float duracion;
    public AudioClip sonido;
}

// Momentos en los que canta el rival (solo para su animación, su voz ya va en la música)
[Serializable]
public class NotaRival
{
    public float tiempo;
    public Direccion direccion;
    public float duracion;
}

[CreateAssetMenu(menuName = "Flechazo/Canción")]
public class Cancion : ScriptableObject
{
    public string id;
    public string nombre;
    public string nombreRival;
    public string dificultad;
    [Range(1, 3)] public int nivel = 1;
    public Color color = Color.white;

    [Header("Música")]
    public AudioClip musica;
    public float bpm = 100f;
    public float duracion = 60f;
    [Tooltip("Segundos que tarda una flecha en bajar desde arriba")]
    public float tiempoVisible = 1.5f;

    public List<NotaCancion> notas = new List<NotaCancion>();
    public List<NotaRival> notasRival = new List<NotaRival>();
}
