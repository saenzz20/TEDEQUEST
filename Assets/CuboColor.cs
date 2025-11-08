using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuboColor : MonoBehaviour
{
    public Color colorAsignado;
    public ColorManager colorManager;

    void OnMouseDown()
    {
        if (!ColorManager.juegoActivo) return;

        bool esCorrecto = colorManager.EsColorCorrecto(colorAsignado);
        string colorHex = ColorUtility.ToHtmlStringRGB(colorAsignado);

        colorManager.SumarPunto(esCorrecto, "#" + colorHex); // aquí pasas ambos parámetros

        Destroy(this.gameObject);
    }

    void Update()
    {
        if (!ColorManager.juegoActivo) return;

        float velocidadBase = 2f;
        int nivel = colorManager != null ? colorManager.ObtenerNivel() : 1;
        float velocidadFinal = velocidadBase + (nivel - 1) * 0.5f;

        transform.Translate(Vector3.down * Time.deltaTime * velocidadFinal);
    }

}
