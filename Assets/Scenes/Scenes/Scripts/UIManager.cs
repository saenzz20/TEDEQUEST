using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager instancia;

    public GameObject panelMensaje;
    public TMP_Text textoMensaje;

    void Awake()
    {
        instancia = this;
        panelMensaje.SetActive(false);
    }

    public void MostrarMensaje(string mensaje)
    {
        textoMensaje.text = mensaje;
        panelMensaje.SetActive(true);
    }

    public void OcultarMensaje()
    {
        panelMensaje.SetActive(false);
    }
}

