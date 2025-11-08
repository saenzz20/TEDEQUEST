// SopaLetrasManager.cs
using UnityEngine;
using System.Collections.Generic;

public class SopaLetrasManager : MonoBehaviour
{
    public Transform xrRigCamera;
    public int filas = 12;
    public int columnas = 11;
    public float espacio = 0.6f;

    public List<string> palabrasObjetivo = new List<string> { "NIÑEZ", "JUEGO", "COLEGIO" };
    public GameObject letraPrefab;

    private char[,] tablero;
    private GameObject[,] letrasGO;
    private List<GameObject> seleccionadas = new List<GameObject>();

    void Start()
    {
        if (xrRigCamera == null)
            xrRigCamera = Camera.main.transform;

        GenerarTablero();
        MostrarPalabras();
    }

    void GenerarTablero()
    {
        tablero = new char[filas, columnas];
        letrasGO = new GameObject[filas, columnas];
        LlenarConPalabras();
        RellenarRestante();
        InstanciarLetras();
    }

    void LlenarConPalabras()
    {
        System.Random rand = new System.Random();
        foreach (string palabra in palabrasObjetivo)
        {
            bool colocada = false;
            int intentos = 0;
            while (!colocada && intentos < 100)
            {
                int dir = rand.Next(0, 2); // 0 = horizontal, 1 = vertical
                int f = dir == 0 ? rand.Next(0, filas) : rand.Next(0, filas - palabra.Length + 1);
                int c = dir == 1 ? rand.Next(0, columnas) : rand.Next(0, columnas - palabra.Length + 1);

                bool puedeColocar = true;
                for (int i = 0; i < palabra.Length; i++)
                {
                    int ff = dir == 0 ? f : f + i;
                    int cc = dir == 1 ? c : c + i;

                    if (tablero[ff, cc] != '\u0000' && tablero[ff, cc] != palabra[i])
                    {
                        puedeColocar = false;
                        break;
                    }
                }

                if (puedeColocar)
                {
                    for (int i = 0; i < palabra.Length; i++)
                    {
                        int ff = dir == 0 ? f : f + i;
                        int cc = dir == 1 ? c : c + i;
                        tablero[ff, cc] = palabra[i];
                    }
                    colocada = true;
                }
                intentos++;
            }
        }
    }

    void RellenarRestante()
    {
        System.Random rand = new System.Random();
        for (int f = 0; f < filas; f++)
        {
            for (int c = 0; c < columnas; c++)
            {
                if (tablero[f, c] == '\u0000')
                {
                    tablero[f, c] = (char)rand.Next(65, 91); // Letras A-Z
                }
            }
        }
    }

    void InstanciarLetras()
    {
        Vector3 inicio = xrRigCamera.position + xrRigCamera.forward * 3f;
        inicio -= new Vector3((columnas - 1) * espacio / 2f, (filas - 1) * espacio / 2f, 0);

        for (int f = 0; f < filas; f++)
        {
            for (int c = 0; c < columnas; c++)
            {
                Vector3 pos = inicio + new Vector3(c * espacio, -f * espacio, 0);
                GameObject letra = Instantiate(letraPrefab, pos, Quaternion.identity);
                letra.GetComponent<TextMesh>().text = tablero[f, c].ToString();
                letra.transform.LookAt(xrRigCamera);
                letra.transform.Rotate(0, 180, 0);
                letra.GetComponent<LetraInteractiva>().Inicializar(this);
                letrasGO[f, c] = letra;
            }
        }
    }

    void MostrarPalabras()
    {
        Vector3 pos = xrRigCamera.position + xrRigCamera.forward * 2f + new Vector3(0, 1.8f, 0);
        GameObject go = new GameObject("PalabrasObjetivo");
        TextMesh tm = go.AddComponent<TextMesh>();
        tm.text = "Palabras: " + string.Join(", ", palabrasObjetivo);
        tm.characterSize = 0.045f;
        tm.fontSize = 100;
        tm.color = Color.blue;
        tm.anchor = TextAnchor.MiddleCenter;
        go.transform.position = pos;
        go.transform.LookAt(xrRigCamera);
        go.transform.Rotate(0, 180, 0);
    }

    // 🔧 Método público para que LetraInteractiva funcione
    public void LetraSeleccionada(GameObject letraGO)
    {
        if (!seleccionadas.Contains(letraGO))
        {
            seleccionadas.Add(letraGO);
            letraGO.GetComponent<TextMesh>().color = Color.yellow;
        }
    }
}
