
// LetraPrefabGenerator.cs
using UnityEngine;

public class LetraPrefabGenerator : MonoBehaviour
{
    [ContextMenu("Crear Letra Prefab")]
    void CrearLetraPrefab()
    {
        GameObject letra = new GameObject("LetraPrefab");
        TextMesh texto = letra.AddComponent<TextMesh>();
        texto.text = "A";
        texto.fontSize = 100;
        texto.characterSize = 0.05f;
        texto.color = Color.black;
        texto.anchor = TextAnchor.MiddleCenter;

        BoxCollider col = letra.AddComponent<BoxCollider>();
        col.size = new Vector3(0.3f, 0.3f, 0.3f);

#if UNITY_EDITOR
        UnityEditor.PrefabUtility.SaveAsPrefabAsset(letra, "Assets/LetraPrefab.prefab");
        UnityEditor.EditorUtility.DisplayDialog("Prefab creado", "Prefab guardado como 'Assets/LetraPrefab.prefab'", "OK");
        GameObject.DestroyImmediate(letra);
#endif
    }
}
