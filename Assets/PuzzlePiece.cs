using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PuzzlePiece : MonoBehaviour
{
    public int piezaID;
    private Vector3 offset;
    private float zDistancia;
    private Camera cam;
    private bool encajada = false;
    private static PuzzlePiece piezaSeleccionada;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (encajada) return;

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit) && hit.transform == transform)
            {
                piezaSeleccionada = this;
                zDistancia = Vector3.Distance(cam.transform.position, transform.position);
                offset = transform.position - cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, zDistancia));
            }
        }

        if (Input.GetMouseButton(0) && piezaSeleccionada == this)
        {
            Vector3 mouseWorld = cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, zDistancia));
            transform.position = mouseWorld + offset;
        }

        if (Input.GetMouseButtonUp(0) && piezaSeleccionada == this)
        {
            PuzzleSlot[] slots = FindObjectsOfType<PuzzleSlot>();
            foreach (var slot in slots)
            {
                if (Vector3.Distance(transform.position, slot.transform.position) < 2.0f)
                {
                    if (slot.EncajarPieza(this))
                        break;
                }
            }

            piezaSeleccionada = null;
        }
    }

    public void Encajar()
    {
        encajada = true;
        GetComponent<Collider>().enabled = false;
        PuzzleManager.Instance.RegistrarEncaje();
    }
}

