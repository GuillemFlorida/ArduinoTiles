using UnityEngine;

// Las cuatro direcciones a las que puede apuntar una flecha (y el joystick).
// "Ninguna" significa que el joystick está en el centro.
public enum Direccion
{
    Izquierda = 0,
    Abajo = 1,
    Arriba = 2,
    Derecha = 3,
    Ninguna = 4
}

public static class DireccionUtil
{
    // Grados que hay que girar el sprite de la flecha, que está dibujado apuntando hacia arriba
    public static float Angulo(Direccion d)
    {
        switch (d)
        {
            case Direccion.Izquierda: return 90f;
            case Direccion.Abajo: return 180f;
            case Direccion.Derecha: return -90f;
            default: return 0f;
        }
    }

    public static Vector2 Vector(Direccion d)
    {
        switch (d)
        {
            case Direccion.Izquierda: return Vector2.left;
            case Direccion.Abajo: return Vector2.down;
            case Direccion.Arriba: return Vector2.up;
            case Direccion.Derecha: return Vector2.right;
            default: return Vector2.zero;
        }
    }

    // Convierte la posición del joystick (-1..1 en cada eje) en una de las cuatro direcciones
    public static Direccion DesdeEje(Vector2 eje, float zonaMuerta)
    {
        if (eje.magnitude < zonaMuerta) return Direccion.Ninguna;

        if (Mathf.Abs(eje.x) > Mathf.Abs(eje.y))
            return eje.x > 0f ? Direccion.Derecha : Direccion.Izquierda;

        return eje.y > 0f ? Direccion.Arriba : Direccion.Abajo;
    }
}
