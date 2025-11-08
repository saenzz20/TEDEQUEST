using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipalManager : MonoBehaviour
{
    public void IrAMenuVR()
    {
        SceneManager.LoadScene("MenuVR");
    }

    public void IrAConfiguracion()
    {
        SceneManager.LoadScene("MenuOpciones");
    }

    public void Salir()
    {
        Application.Quit();
        Debug.Log("Saliendo de la aplicación...");
    }
}

