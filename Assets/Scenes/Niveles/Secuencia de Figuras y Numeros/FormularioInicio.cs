using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FormularioInicio : MonoBehaviour
{
    public GameObject panelFormulario;
    public TMP_InputField inputNombre;
    public TMP_InputField inputEdad;
    public Button botonComenzar;

    private FiguraGameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<FiguraGameManager>();
        panelFormulario.SetActive(true);
        botonComenzar.onClick.AddListener(EnviarFormulario);
    }

    void EnviarFormulario()
    {
        string nombre = inputNombre.text;
        string edad = inputEdad.text;

        if (!string.IsNullOrEmpty(nombre) && !string.IsNullOrEmpty(edad))
        {
            gameManager.RegistrarDatosJugador(nombre, edad);
            panelFormulario.SetActive(false);
            gameManager.IniciarJuegoDesdeFormulario();
        }
        else
        {
            Debug.LogWarning("Debes llenar todos los campos antes de comenzar.");
        }
    }
}

