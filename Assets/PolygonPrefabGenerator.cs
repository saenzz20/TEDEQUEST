#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.XR.Interaction.Toolkit;

public class PolygonPrefabGenerator : MonoBehaviour
{
    [MenuItem("Tools/Generar Figuras Interactivas 3D")]
    public static void GenerarFiguras()
    {
        string folderPath = "Assets/Prefabs/Figuras";
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");

        if (!AssetDatabase.IsValidFolder(folderPath))
            AssetDatabase.CreateFolder("Assets/Prefabs", "Figuras");

        for (int sides = 3; sides <= 8; sides++)
        {
            GameObject figura = CrearPrismaPoligonal(sides, 0.4f); // Altura del prisma

            string path = $"{folderPath}/Figura_{sides}Lados.prefab";
            PrefabUtility.SaveAsPrefabAssetAndConnect(figura, path, InteractionMode.UserAction);

            figura.transform.position = new Vector3((sides - 5) * 2.5f, 1f, 0);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("✅ Figuras 3D con grosor generadas correctamente.");
    }

    static GameObject CrearPrismaPoligonal(int sides, float height)
    {
        GameObject go = new GameObject($"Figura_{sides}Lados");

        var mf = go.AddComponent<MeshFilter>();
        var mr = go.AddComponent<MeshRenderer>();
        var mc = go.AddComponent<MeshCollider>();
        go.AddComponent<XRGrabInteractable>();

        Mesh mesh = new Mesh();

        Vector3[] topVertices = new Vector3[sides];
        Vector3[] bottomVertices = new Vector3[sides];

        float angleStep = 2 * Mathf.PI / sides;

        for (int i = 0; i < sides; i++)
        {
            float angle = i * angleStep;
            float x = Mathf.Cos(angle);
            float z = Mathf.Sin(angle);
            topVertices[i] = new Vector3(x, height / 2, z);
            bottomVertices[i] = new Vector3(x, -height / 2, z);
        }

        // Crear lista de vértices
        var vertices = new System.Collections.Generic.List<Vector3>();
        vertices.AddRange(topVertices);
        vertices.AddRange(bottomVertices);

        // Crear triángulos
        var triangles = new System.Collections.Generic.List<int>();

        // Caras laterales
        for (int i = 0; i < sides; i++)
        {
            int next = (i + 1) % sides;
            int top1 = i;
            int top2 = next;
            int bottom1 = i + sides;
            int bottom2 = next + sides;

            // Primer triángulo
            triangles.Add(top1);
            triangles.Add(bottom1);
            triangles.Add(bottom2);

            // Segundo triángulo
            triangles.Add(top1);
            triangles.Add(bottom2);
            triangles.Add(top2);
        }

        // Tapa superior
        for (int i = 1; i < sides - 1; i++)
        {
            triangles.Add(0);
            triangles.Add(i);
            triangles.Add(i + 1);
        }

        // Tapa inferior
        for (int i = 1; i < sides - 1; i++)
        {
            triangles.Add(sides);
            triangles.Add(sides + i + 1);
            triangles.Add(sides + i);
        }

        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();

        mf.mesh = mesh;
        mc.sharedMesh = mesh;

        Material mat = new Material(Shader.Find("Standard"));
        mat.color = Random.ColorHSV();
        mr.material = mat;

        return go;
    }
}
#endif
