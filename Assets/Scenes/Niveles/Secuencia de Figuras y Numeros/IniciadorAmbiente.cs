using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IniciadorAmbiente : MonoBehaviour
{
    void Start()
    {
        GetComponent<AmbienteSalaGamer>().CrearAmbiente();
    }
}
