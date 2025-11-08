using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EscenaInicialManager : MonoBehaviour
{
    public GameObject xrRigPrefab; // Prefab del XR Rig (si ya tienes uno creado)
    public GameObject[] objetosInteractivos; // Array de frutas u objetos (prefabs)

    void Start()
    {
        GameObject luz = new GameObject("LuzDireccional");
        Light lightComp = luz.AddComponent<Light>();
        lightComp.type = LightType.Directional;
        lightComp.intensity = 1.5f;
        luz.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        CrearSuelo();
        CrearPared();
        ColocarXRRig();
        GenerarFrutas();
    }

    void CrearSuelo()
    {
        GameObject suelo = GameObject.CreatePrimitive(PrimitiveType.Plane);
        suelo.transform.localScale = new Vector3(3, 1, 3);
        suelo.transform.position = Vector3.zero;
        suelo.GetComponent<Renderer>().material.color = Color.green;
    }

    void CrearPared()
    {
        GameObject pared = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pared.transform.localScale = new Vector3(6, 3, 0.1f);
        pared.transform.position = new Vector3(0, 1.5f, 3);
        pared.GetComponent<Renderer>().material.color = Color.gray;
    }

    void ColocarXRRig()
    {
        if (xrRigPrefab != null)
        {
            Instantiate(xrRigPrefab, new Vector3(0, 0, -2), Quaternion.identity);
        }
        else
        {
            Debug.LogWarning("No se asignó un XR Rig prefab.");
        }
    }

    void GenerarFrutas()
    {
        float separacion = 2f;
        for (int i = 0; i < objetosInteractivos.Length; i++)
        {
            GameObject fruta = Instantiate(objetosInteractivos[i]);
            fruta.transform.position = new Vector3((i - 1) * separacion, 1f, 1f); // ? antes estaba 0.5f
            fruta.transform.localScale = Vector3.one * 1.5f; // antes estaba 0.5f
        }
    }
}

