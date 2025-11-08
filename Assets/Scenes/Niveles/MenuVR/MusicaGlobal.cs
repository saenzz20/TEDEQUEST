using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicaGlobal : MonoBehaviour
{
    private static MusicaGlobal instancia;

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject); // No destruir al cambiar de escena
        }
        else
        {
            Destroy(gameObject); // Evitar duplicados
        }
    }
}

