using UnityEngine;

public class FiguraInteractiva : MonoBehaviour
{
    public bool esCorrecta = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hand"))
        {
            if (esCorrecta)
            {
                MostrarMensaje("¡Correcto!", Color.green);
            }
            else
            {
                MostrarMensaje("Incorrecto", Color.red);
            }
        }
    }

    void MostrarMensaje(string mensaje, Color color)
    {
        GameObject texto = new GameObject("Mensaje");
        var tm = texto.AddComponent<TextMesh>();
        tm.text = mensaje;
        tm.fontSize = 70;
        tm.characterSize = 0.03f;
        tm.color = color;
        tm.anchor = TextAnchor.MiddleCenter;

        texto.transform.position = transform.position + new Vector3(0, 0.5f, 0);
        texto.transform.LookAt(Camera.main.transform);
        texto.transform.Rotate(0, 180, 0);

        Destroy(texto, 2f); // Elimina el mensaje después de 2 segundos
    }
}

