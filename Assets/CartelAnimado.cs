using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CartelAnimado : MonoBehaviour
{
    private TextMesh texto;
    private float velocidad = 1f;
    private float alturaOriginal;

    void Start()
    {
        texto = GetComponent<TextMesh>();
        alturaOriginal = transform.parent.position.y;
    }

    void Update()
    {
        // Animar color
        float t = Mathf.PingPong(Time.time, 1f);
        texto.color = Color.Lerp(Color.cyan, Color.magenta, t);

        // Movimiento flotante suave (sube y baja un poco)
        Vector3 pos = transform.parent.position;
        pos.y = alturaOriginal + Mathf.Sin(Time.time * velocidad) * 0.2f;
        transform.parent.position = pos;
    }
}

