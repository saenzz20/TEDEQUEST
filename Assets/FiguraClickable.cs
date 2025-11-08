// FiguraClickable.cs
using UnityEngine;

public class FiguraClickable : MonoBehaviour
{
    public bool esCorrecta;
    public FiguraGameManager gameManager;
    public bool interactuable = true;

    void OnMouseDown()
    {
        if (!interactuable) return;
        interactuable = false;
        MostrarMensaje(esCorrecta ? "¡Correcto!" : "Incorrecto", esCorrecta ? Color.green : Color.red);
        Invoke(nameof(Registrar), 1.2f);
    }

    void MostrarMensaje(string mensaje, Color color)
    {
        GameObject texto = new GameObject("MensajeFeedback");
        var tm = texto.AddComponent<TextMesh>();
        tm.text = mensaje;
        tm.fontSize = 70;
        tm.characterSize = 0.03f;
        tm.color = color;
        tm.anchor = TextAnchor.MiddleCenter;

        texto.transform.position = transform.position + new Vector3(0, 0.5f, 0);
        texto.transform.LookAt(Camera.main.transform);
        texto.transform.Rotate(0, 180, 0);

        Destroy(texto, 1.5f);
    }

    void Registrar()
    {
        gameManager.RegistrarRespuesta(esCorrecta);
    }
}