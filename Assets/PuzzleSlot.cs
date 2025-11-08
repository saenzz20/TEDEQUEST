using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PuzzleSlot : MonoBehaviour
{
    public int slotID;
    public bool ocupado = false;

    public bool EncajarPieza(PuzzlePiece pieza)
    {
        if (!ocupado && pieza.piezaID == slotID)
        {
            pieza.transform.position = transform.position;
            pieza.Encajar();
            ocupado = true;
            return true;
        }
        return false;
    }
}


