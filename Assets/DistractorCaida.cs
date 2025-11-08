using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DistractorCaida : MonoBehaviour
{
    public float velocidad = 2f;
    private Renderer rend;
    private float tiempoCambio = 0f;
    public float intervaloCambio = 0.5f; // cada medio segundo

    void Start()
    {
        rend = GetComponent<Renderer>();
        CambiarColor();
    }

    void Update()
    {
        if (!ColorManager.juegoActivo) return;

        // Caída
        transform.Translate(Vector3.down * velocidad * Time.deltaTime);

        // Cambio de color con intervalo
        tiempoCambio += Time.deltaTime;
        if (tiempoCambio >= intervaloCambio)
        {
            CambiarColor();
            tiempoCambio = 0f;
        }
    }

    void CambiarColor()
    {
        Color nuevoColor = new Color(Random.value, Random.value, Random.value);
        rend.material.color = nuevoColor;
    }
}

