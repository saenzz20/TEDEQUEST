using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerDeColores : MonoBehaviour
{
    public GameObject prefabCubo;
    public Transform puntoSpawn;
    public float intervalo = 1.5f;
    public ColorManager colorManager;
    public GameObject prefabDistractor;


    void Start()
    {
        InvokeRepeating("GenerarCubo", 1f, intervalo);
    }

    void GenerarCubo()
    {
        if (!ColorManager.juegoActivo) return;

        // Definir los límites aleatorios
        float rangoX = Random.Range(-2f, 2f);  // puedes ajustar el rango según la escena
        float rangoZ = Random.Range(-2f, 2f);  // si no usas Z, ponlo fijo como 0

        Vector3 posicionAleatoria = new Vector3(rangoX, puntoSpawn.position.y, rangoZ);

        GameObject cubo = Instantiate(prefabCubo, posicionAleatoria, Quaternion.identity);
        Renderer renderer = cubo.GetComponent<Renderer>();

        Color colorObjetivo = colorManager.colorObjetivo;
        Color[] otrosColores = { Color.red, Color.green, Color.blue, Color.yellow };

        // 70% de probabilidad de generar el color objetivo
        float probabilidadObjetivo = 0.7f;
        Color colorAleatorio;

        if (Random.value < probabilidadObjetivo)
        {
            colorAleatorio = colorObjetivo;
        }
        else
        {
            // Elegir un color distinto al objetivo
            List<Color> restantes = new List<Color>(otrosColores);
            restantes.Remove(colorObjetivo);
            colorAleatorio = restantes[Random.Range(0, restantes.Count)];
        }

        renderer.material.color = colorAleatorio;

        CuboColor cuboScript = cubo.GetComponent<CuboColor>();
        if (cuboScript != null)
        {
            cuboScript.colorAsignado = colorAleatorio;
            cuboScript.colorManager = this.colorManager;
        }
        // PROBABILIDAD DE DISTRACTOR (ajustable)
        if (Random.value < 0.4f)  // 40% de probabilidad
        {
            float dx = Random.Range(-2f, 2f);
            float dz = Random.Range(-2f, 2f);
            Vector3 posicion = new Vector3(dx, puntoSpawn.position.y, dz);
            Instantiate(prefabDistractor, posicion, Quaternion.identity);
        }

    }

}
