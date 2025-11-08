using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class FigureOptionVR : XRGrabInteractable
{
    public GameManagerVRLogic manager;
    public bool isCorrect;

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        if (manager != null)
            manager.OnFigureSelected(isCorrect);
    }

    void OnMouseDown()
    {
        // Solo para modo editor
        if (manager != null)
            manager.OnFigureSelected(isCorrect);
    }
}
