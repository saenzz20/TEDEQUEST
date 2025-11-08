using UnityEngine;

public class SimpleInteractor : MonoBehaviour
{
    [Header("Config")]
    public LayerMask interactableLayer = ~0; // por defecto todo


    [Header("For editor testing")]
    public Camera mainCamera;


    private void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
    }


    private void Update()
    {
        // Soporta click con mouse para pruebas en Editor
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, interactableLayer))
            {
                var ac = hit.collider.GetComponentInParent<AnimalController>();
                if (ac != null) ac.OnSelected();
            }
        }
    }


    // Método para conectar desde XR Interaction Toolkit: llamar desde evento de Select.
    // Ej: onSelectEnter -> arrastra el gameObject que contenga este script y selecciona SimpleInteractor.XRSelect
    public void XRSelect(GameObject selected)
    {
        if (selected == null) return;
        var ac = selected.GetComponentInParent<AnimalController>();
        if (ac != null) ac.OnSelected();
    }
}