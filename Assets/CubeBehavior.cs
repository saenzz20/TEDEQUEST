using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CubeBehavior : XRBaseInteractable
{
    public TDAHGameManager manager;
    public bool isCorrect = false;
    public float colorChangeInterval = 2f;

    private float timer = 0f;
    private Renderer rend;
    private string currentColorName;

    protected override void Awake()
    {
        base.Awake();
        rend = GetComponent<Renderer>();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        ChangeColor();
    }

    void Update()
    {
        if (!manager) return;

        timer += Time.deltaTime;
        if (timer >= colorChangeInterval)
        {
            ChangeColor();
            timer = 0f;
        }
    }

    void ChangeColor()
    {
        currentColorName = manager.GetRandomColor();
        isCorrect = currentColorName == manager.GetCurrentTargetColor();
        rend.material.color = manager.GetColor(currentColorName);
    }

    // 📌 Para VR
    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        HandleSelection();
    }

    // 📌 Para pruebas con clic de mouse
    void OnMouseDown()
    {   
        HandleSelection();
    }

    void HandleSelection()
    {
        if (manager != null)
        {
            manager.AddPoint(isCorrect);
            Destroy(gameObject);
        }
    }
}
