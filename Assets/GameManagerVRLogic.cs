using UnityEngine;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections.Generic;

public class GameManagerVRLogic : MonoBehaviour
{
    public GameObject[] sequencePrefabs;   // Triángulo, Cuadrado, Pentágono
    public GameObject[] optionPrefabs;     // Hexágono (correcto), Heptágono, Octágono
    public Transform sequenceParent;
    public Transform optionsParent;
    public TextMeshProUGUI instructionText;
    public Transform playerCamera;

    void Start()
    {
        PositionElements();
        ShowSequenceLevel1();
    }

    void PositionElements()
    {
        if (!playerCamera) playerCamera = Camera.main.transform;

        // Base frente al jugador a 1.3m de altura
        Vector3 basePos = playerCamera.position + playerCamera.forward * 2f;
        basePos.y = 1.3f;

        sequenceParent.position = basePos + Vector3.up * 0.3f;
        optionsParent.position = basePos + Vector3.down * 0.5f;

        // Posicionar texto visible sobre las figuras
        if (instructionText)
        {
            instructionText.transform.position = basePos + new Vector3(0, 0.8f, 0);
            instructionText.transform.LookAt(playerCamera);
            instructionText.transform.Rotate(0, 180, 0); // Corregir rotación hacia el jugador
        }
    }

    void ShowSequenceLevel1()
    {
        if (instructionText)
            instructionText.text = "¿Cuál es la siguiente figura?";

        // Limpiar anteriores
        foreach (Transform child in sequenceParent) Destroy(child.gameObject);
        foreach (Transform child in optionsParent) Destroy(child.gameObject);

        // Altura de filas
        float alturaSecuencia = 1.4f;  // fila superior
        float alturaOpciones = 0.6f;   // fila inferior

        // Base de distancia horizontal
        float separacionX = 1.6f;

        // SECUENCIA: Triángulo, Cuadrado, Pentágono
        for (int i = 0; i < 3; i++)
        {
            Vector3 pos = new Vector3((i - 1) * separacionX, alturaSecuencia, 2.5f);
            GameObject figura = Instantiate(sequencePrefabs[i], pos, Quaternion.identity, sequenceParent);
            PrepararFigura(figura);
        }

        // OPCIONES: Hexágono (correcta), Heptágono, Octágono
        List<int> orden = new List<int> { 0, 1, 2 };
        Mezclar(orden);

        for (int i = 0; i < orden.Count; i++)
        {
            int index = orden[i];
            Vector3 pos = new Vector3((i - 1) * separacionX, alturaOpciones, 2.5f);
            GameObject opcion = Instantiate(optionPrefabs[index], pos, Quaternion.identity, optionsParent);
            PrepararFigura(opcion);

            FigureOptionVR fo = opcion.GetComponent<FigureOptionVR>();
            if (!fo) fo = opcion.AddComponent<FigureOptionVR>();

            fo.manager = this;
            fo.isCorrect = (index == 0); // Primera figura del array es la correcta
        }
    }


    void PrepararFigura(GameObject figura)
    {
        // Hacer que las figuras no se caigan
        Rigidbody rb = figura.GetComponent<Rigidbody>();
        if (!rb) rb = figura.AddComponent<Rigidbody>();
        rb.isKinematic = true;

        Collider col = figura.GetComponent<Collider>();
        if (!col) figura.AddComponent<BoxCollider>();
    }

    void Mezclar(List<int> lista)
    {
        for (int i = lista.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = lista[i];
            lista[i] = lista[j];
            lista[j] = temp;
        }
    }

    public void OnFigureSelected(bool isCorrect)
    {
        if (instructionText)
        {
            instructionText.text = isCorrect
                ? "✅ ¡Correcto! Bien hecho."
                : "❌ Intenta de nuevo.";
        }
    }
}
