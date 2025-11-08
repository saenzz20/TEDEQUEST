using UnityEngine;

public class CubeAutoBehavior : MonoBehaviour
{
    public TDAHGameManager manager;
    public bool isCorrect;

    void OnMouseDown()
    {
        if (manager == null) return;
        manager.AddPoint(isCorrect);
        Destroy(gameObject);
    }
}
