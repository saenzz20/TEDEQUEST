using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance;
    private int totalPiezas;
    private int piezasEncajadas = 0;

    void Awake()
    {
        Instance = this;
    }

    public void SetTotal(int total)
    {
        totalPiezas = total;
    }

    public void RegistrarEncaje()
    {
        piezasEncajadas++;
        if (piezasEncajadas == totalPiezas)
        {
            Debug.Log("✅ ¡Puzzle completo!");
            GameObject mensaje = GameObject.Find("MensajeCorrecto");
            if (mensaje) mensaje.SetActive(true);
        }
    }
}