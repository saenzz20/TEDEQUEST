using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OpcionesManager : MonoBehaviour
{
    public Slider sliderVolumen;
    public Button botonMusica;
    public Button botonVolver;

    private AudioSource musicaFondo;

    void Start()
    {
        GameObject objMusica = GameObject.FindWithTag("MusicaGlobal");
        if (objMusica != null)
        {
            musicaFondo = objMusica.GetComponent<AudioSource>();
            sliderVolumen.value = musicaFondo.volume;
            sliderVolumen.onValueChanged.AddListener(CambiarVolumen);
            botonMusica.onClick.AddListener(ToggleMusica);
            botonVolver.onClick.AddListener(() => SceneManager.LoadScene("MenuPrincipal"));
        }
        else
        {
            Debug.LogWarning("No se encontró objeto con tag 'MusicaGlobal'");
        }
    }

    public void CambiarVolumen(float valor)
    {
        if (musicaFondo != null)
            musicaFondo.volume = valor;
    }

    public void ToggleMusica()
    {
        if (musicaFondo != null)
            musicaFondo.mute = !musicaFondo.mute;
    }
}
