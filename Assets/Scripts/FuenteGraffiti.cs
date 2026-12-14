using System;
using UnityEngine;

// El alfabeto de grafiti dibujado para el juego: una textura con todas las letras
// en dos versiones (para que "tiemblen" como una animación hecha a mano).
[CreateAssetMenu(menuName = "Flechazo/Fuente graffiti")]
public class FuenteGraffiti : ScriptableObject
{
    [Serializable]
    public struct Letra { public string caracter; public float ancho; }

    public Texture2D atlas;
    public int columnas = 12;
    public int filas = 5;
    public Vector2 celda = new Vector2(150f, 200f);
    public Letra[] letras;

    public int Buscar(char c)
    {
        for (int i = 0; i < letras.Length; i++)
            if (letras[i].caracter[0] == c) return i;
        return -1;
    }

    // Trozo de la textura que ocupa una letra. La versión 0 está arriba y la 1 debajo.
    public Rect Uv(int indice, int version)
    {
        int col = indice % columnas;
        int fila = indice / columnas + version * filas;
        float w = 1f / columnas, h = 1f / (filas * 2);
        return new Rect(col * w, 1f - (fila + 1) * h, w, h);
    }
}
