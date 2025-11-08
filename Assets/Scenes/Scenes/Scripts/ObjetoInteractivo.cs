using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjetoInteractivo : MonoBehaviour
{
    public string mensaje = "¡Interacción!";
    public AudioClip sonido;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        if (sonido != null)
        {
            audioSource.clip = sonido;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Asegúrate que solo reaccione a objetos del jugador (puedes etiquetar la XR Rig si usas VR)
        if (other.CompareTag("Player") || other.name.Contains("Hand") || other.name.Contains("Controller"))
        {
            Debug.Log(mensaje);
            if (sonido != null)
            {
                audioSource.Play();
            }
        }
    }
}

