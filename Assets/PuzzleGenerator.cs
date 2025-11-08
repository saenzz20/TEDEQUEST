using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class PuzzleGenerator : MonoBehaviour
{
    public int gridSize = 3;
    public float spacing = 1.5f; // Espaciado ajustado para que coincida con tamaño de piezas

    void Start()
    {
        GeneratePuzzle();
    }

    void GeneratePuzzle()
    {
        Texture2D texture = Resources.Load<Texture2D>("puzzle");
        if (!texture)
        {
            Debug.LogError("No se encontró puzzle.png en Resources.");
            return;
        }

        float pieceWidth = texture.width / gridSize;
        float pieceHeight = texture.height / gridSize;

        PuzzleManager.Instance.SetTotal(gridSize * gridSize);

        for (int y = 0; y < gridSize; y++)
        {
            for (int x = 0; x < gridSize; x++)
            {
                int index = y * gridSize + x;

                // Crear SLOT
                GameObject slot = GameObject.CreatePrimitive(PrimitiveType.Quad);
                slot.name = "Slot_" + index;
                slot.transform.position = new Vector3(x * spacing, -y * spacing, 0);
                slot.transform.localScale = Vector3.one * 1.0f; // Tamaño acorde a la pieza
                slot.GetComponent<Renderer>().material.color = Color.gray;
                slot.AddComponent<BoxCollider>();
                PuzzleSlot ps = slot.AddComponent<PuzzleSlot>();
                ps.slotID = index;

                // Crear PIEZA
                Rect rect = new Rect(x * pieceWidth, (gridSize - 1 - y) * pieceHeight, pieceWidth, pieceHeight);
                Sprite sprite = Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), 100);

                GameObject piece = new GameObject("Pieza_" + index);
                piece.transform.position = new Vector3(Random.Range(-6f, 6f), Random.Range(4f, 7f), 0);
                piece.transform.localScale = Vector3.one * 1.0f; // Mismo tamaño que el slot
                SpriteRenderer sr = piece.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;

                piece.AddComponent<BoxCollider>();
                PuzzlePiece pp = piece.AddComponent<PuzzlePiece>();
                pp.piezaID = index;
            }
        }
    }
}
