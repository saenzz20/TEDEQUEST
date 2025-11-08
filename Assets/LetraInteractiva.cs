using UnityEngine;

public class LetraInteractiva : MonoBehaviour
{
    private SopaLetrasManager manager;

    public void Inicializar(SopaLetrasManager mgr)
    {
        manager = mgr;
    }

    void OnMouseDown()
    {
        if (manager != null)
        {
            manager.LetraSeleccionada(this.gameObject);
        }
        else
        {
            Debug.LogWarning("No se ha asignado el SopaLetrasManager en LetraInteractiva.");
        }
    }
}
