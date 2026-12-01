using UnityEngine;
using System.IO.Ports;
using System.Collections.Generic;

public class ArduinoReceiver : MonoBehaviour
{
    [Header("Conexión Puerto USB")]
    public string puertoCom = "COM8"; // Asegúrate de que coincida con tu puerto real
    public int baudios = 115200;

    [Header("Referencias Visuales (Arrastrar en el Inspector)")]
    public GameObject prefabTecla;          // El prefab de la tecla negra
    public Transform[] posicionesCarriles;  // Array con los 4 Transforms (puntos de salida arriba)
    public Collider2D zonaPulsacion;       // Collider 2D de la HitZone inferior

    [Header("Ajustes de Jugabilidad")]
    public float velocidadCaida = 6f;       // Velocidad a la que bajan las teclas
    public float intervaloSpawn = 1.0f;     // Cada cuántos segundos cae una nueva tecla
    public int puntos = 0;

    private float temporizadorSpawn = 0f;
    private SerialPort puertoSerie;
    private List<GameObject> teclasActivas = new List<GameObject>();

    void Start()
    {
        // Conectar al puerto Serie
        puertoSerie = new SerialPort(puertoCom, baudios);
        puertoSerie.ReadTimeout = 10;

        try
        {
            puertoSerie.Open();
            Debug.Log("<color=green>Conectado a Arduino con éxito en " + puertoCom + "</color>");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error al abrir el puerto " + puertoCom + ": " + e.Message);
        }
    }

    void Update()
    {
        // 1. Escuchar los mensajes del Arduino por USB
        LeerPuertoSerie();

        // 2. Mover las teclas hacia abajo cada frame
        MoverTeclas();

        // 3. Generar teclas continuamente de forma automática
        temporizadorSpawn += Time.deltaTime;
        if (temporizadorSpawn >= intervaloSpawn)
        {
            temporizadorSpawn = 0f;
            if (posicionesCarriles != null && posicionesCarriles.Length > 0)
            {
                int carrilAleatorio = Random.Range(0, posicionesCarriles.Length);
                SpawnTecla(carrilAleatorio);
            }
        }
    }

    void LeerPuertoSerie()
    {
        if (puertoSerie != null && puertoSerie.IsOpen)
        {
            try
            {
                string linea = puertoSerie.ReadLine().Trim();
                if (!string.IsNullOrEmpty(linea))
                {
                    ProcesarComando(linea);
                }
            }
            catch (System.TimeoutException)
            {
                // Sin datos en este frame
            }
        }
    }

    void ProcesarComando(string comando)
    {
        switch (comando)
        {
            case "BTN,1": IntentarGolpeCarril(0); break;
            case "BTN,2": IntentarGolpeCarril(1); break;
            case "BTN,3": IntentarGolpeCarril(2); break;
            case "BTN,4": IntentarGolpeCarril(3); break;
        }
    }

    // Llama a esta función para hacer aparecer una nueva tecla en un carril (0 a 3)
    public void SpawnTecla(int indiceCarril)
    {
        if (prefabTecla == null)
        {
            Debug.LogWarning("¡Atención! Falta arrastrar el PrefabTecla en el Inspector de ArduinoReceiver.");
            return;
        }

        if (posicionesCarriles == null || indiceCarril < 0 || indiceCarril >= posicionesCarriles.Length) return;
        if (posicionesCarriles[indiceCarril] == null) return;

        Vector3 posSalida = posicionesCarriles[indiceCarril].position;
        GameObject nuevaTecla = Instantiate(prefabTecla, posSalida, Quaternion.identity);

        // Etiquetar a qué carril pertenece
        nuevaTecla.name = "Tecla_Carril_" + indiceCarril;
        teclasActivas.Add(nuevaTecla);
    }

    void MoverTeclas()
    {
        for (int i = teclasActivas.Count - 1; i >= 0; i--)
        {
            GameObject tecla = teclasActivas[i];
            if (tecla != null)
            {
                tecla.transform.Translate(Vector3.down * velocidadCaida * Time.deltaTime);

                // Si la tecla sobrepasa la zona inferior sin ser destruida -> Fallo
                if (zonaPulsacion != null && tecla.transform.position.y < (zonaPulsacion.bounds.min.y - 0.5f))
                {
                    Debug.Log("<color=red>¡FALLO! Una tecla ha caído al vacío.</color>");
                    Destroy(tecla);
                    teclasActivas.RemoveAt(i);
                }
            }
        }
    }

    void IntentarGolpeCarril(int indiceCarril)
    {
        bool acierto = false;

        for (int i = 0; i < teclasActivas.Count; i++)
        {
            GameObject tecla = teclasActivas[i];
            if (tecla == null) continue;

            // Comprobar si la tecla pertenece al carril presionado
            if (tecla.name == "Tecla_Carril_" + indiceCarril)
            {
                // Comprobar si la posición de la tecla está dentro de la Zona de Pulsación
                if (zonaPulsacion != null && zonaPulsacion.bounds.Contains(tecla.transform.position))
                {
                    Debug.Log("<color=cyan>¡HIT! Acierto en Carril " + (indiceCarril + 1) + "</color>");
                    puntos += 10;
                    acierto = true;

                    Destroy(tecla);
                    teclasActivas.RemoveAt(i);
                    break;
                }
            }
        }

        if (!acierto)
        {
            Debug.Log("Pulsación a destiempo en el carril: " + (indiceCarril + 1));
        }
    }

    void OnApplicationQuit()
    {
        if (puertoSerie != null && puertoSerie.IsOpen)
        {
            puertoSerie.Close();
        }
    }
}