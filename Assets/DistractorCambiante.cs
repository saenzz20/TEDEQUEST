using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DistractorCambiante : MonoBehaviour
{

    private Renderer rend;
    private float velocidadCambio = 2f;
    private Color[] colores = { Color.magenta, Color.cyan, Color.white, Color.yellow };

    void Start()
    {

        rend = GetComponent<Renderer>();
        InvokeRepeating("CambiarColor", 0f, velocidadCambio);
    }

    void CambiarColor()
    {
        int index = Random.Range(0, colores.Length);
        rend.material.color = colores[index];
    }

    void Update()
    {
        // Opcional: giro lento
        transform.Rotate(Vector3.up * 30f * Time.deltaTime);
    }
}

