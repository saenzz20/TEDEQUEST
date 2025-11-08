using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Distractor : MonoBehaviour
{
    private float velocidadRotacion = 100f;
    private float amplitud = 1f; // cuánto se mueve hacia los lados
    private float frecuencia = 2f; // qué tan rápido lo hace

    private Vector3 posicionInicial;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        // Rotación constante
        transform.Rotate(Vector3.up * velocidadRotacion * Time.deltaTime);

        // Movimiento de lado a lado
        float desplazamiento = Mathf.Sin(Time.time * frecuencia) * amplitud;
        transform.position = new Vector3(posicionInicial.x + desplazamiento, transform.position.y, transform.position.z);
    }
}

