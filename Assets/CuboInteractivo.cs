using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuboInteractivo : MonoBehaviour
{
    private ColorManager colorManager;

    void Start()
    {
        // Encuentra automáticamente al ColorManager en escena
        colorManager = FindObjectOfType<ColorManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!ColorManager.juegoActivo) return;

        if (other.CompareTag("Hand"))
        {
            Color colorDelCubo = GetComponent<Renderer>().material.color;
            bool esCorrecto = colorManager.EsColorCorrecto(colorDelCubo);
            string nombreDelColor = NombreDesdeColor(colorDelCubo);

            colorManager.SumarPunto(esCorrecto, nombreDelColor);
            Destroy(gameObject);
        }
    }

    string NombreDesdeColor(Color color)
    {
        if (color == Color.red) return "rojo";
        if (color == Color.green) return "verde";
        if (color == Color.blue) return "azul";
        if (color == Color.yellow) return "amarillo";
        return "desconocido";
    }
}

