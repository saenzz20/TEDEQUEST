using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicaGlobalPersistente : MonoBehaviour
{
    private static MusicaGlobalPersistente instancia;

    // Nombres de escenas donde debe detenerse la música
    private string[] escenasSinMusica = {
        "AtraparCubos",
        "SecuenciadeFiguras",
        "CubosdeColores",
        "Escena_OrdenaTuMundo"
    };

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject); // Evita duplicados
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        foreach (string nombre in escenasSinMusica)
        {
            if (scene.name == nombre)
            {
                Destroy(gameObject); // Elimina la música si entra a una escena de juego
                break;
            }
        }
    }
}
