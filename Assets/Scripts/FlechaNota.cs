using UnityEngine;

// Una flecha que baja por la pista. No se mueve por velocidad: su altura se calcula
// con el tiempo de la canción, así llega siempre clavada al golpe.
public class FlechaNota : MonoBehaviour
{
    public SpriteRenderer dibujo;
    [Tooltip("Sprites en el orden izquierda, abajo, arriba, derecha")]
    public Sprite[] spritesPorDireccion;

    public NotaCancion Nota { get; private set; }

    private float ySalida, yLlegada, tiempoVisible;
    private bool fallada;

    public void Preparar(NotaCancion nota, Vector3 salida, float yReceptor, float visible)
    {
        Nota = nota;
        ySalida = salida.y;
        yLlegada = yReceptor;
        tiempoVisible = visible;
        transform.position = salida;
        dibujo.sprite = spritesPorDireccion[(int)nota.direccion];
        dibujo.transform.localRotation = Quaternion.Euler(0f, 0f, DireccionUtil.Angulo(nota.direccion));
    }

    public void Colocar(double tiempoCancion)
    {
        float falta = (float)(Nota.tiempo - tiempoCancion) / tiempoVisible;   // 1 arriba, 0 en el receptor
        Vector3 p = transform.position;
        p.y = Mathf.LerpUnclamped(yLlegada, ySalida, falta);
        transform.position = p;
    }

    // Al fallarla se apaga y sigue cayendo hasta salir de la pantalla
    public void Apagar()
    {
        fallada = true;
        dibujo.color = new Color(0.45f, 0.42f, 0.55f, 0.65f);
    }

    public bool Apagada { get { return fallada; } }
}
