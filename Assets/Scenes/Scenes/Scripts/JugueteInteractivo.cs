using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JugueteInteractivo : MonoBehaviour
{
    public string mensaje;
    public AudioClip sonido;

    private AudioSource audioSource;
    private bool jugadorCerca = false;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !jugadorCerca)
        {
            jugadorCerca = true;

            if (!string.IsNullOrEmpty(mensaje))
                UIManager.instancia.MostrarMensaje(mensaje);

            if (sonido != null)
            {
                audioSource.clip = sonido;
                audioSource.Play();
                Invoke(nameof(DetenerSonido), 3f);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = false;
            UIManager.instancia.OcultarMensaje();
            CancelInvoke(nameof(DetenerSonido));
            audioSource.Stop();
        }
    }

    void DetenerSonido()
    {
        audioSource.Stop();
    }
}


