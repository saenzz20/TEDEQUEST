// Asegúrate de tener TextMeshPro en tu proyecto
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;


public class AttentionTestGame : MonoBehaviour
{
    public GameObject cubePrefab;
    private string targetColor;
    private int score = 0;
    private float levelTime = 60f; // 1 minuto de juego
    private float timeLeft;
    private float spawnInterval = 3f;
    private float reactionStartTime;
    private int totalCorrect = 0;
    private int totalErrors = 0;
    private List<float> reactionTimes = new List<float>();

    private TMP_Text scoreText;
    private TMP_Text instructionText;
    private TMP_Text timerText;

    private readonly Color[] colors = { Color.red, Color.green, Color.blue };

    void Start()
    {
        timeLeft = levelTime;
        SetupUI();
        InvokeRepeating("SpawnCube", 1f, spawnInterval);
        InvokeRepeating("ChangeTargetColor", 0f, 10f);
        ChangeTargetColor();
    }

    void Update()
    {
        timeLeft -= Time.deltaTime;
        timerText.text = "Tiempo: " + Mathf.CeilToInt(timeLeft);

        if (timeLeft <= 0)
        {
            CancelInvoke();
            EndLevel();
        }
    }

    void SetupUI()
    {
        GameObject canvasGO = new GameObject("Canvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        scoreText = CreateText(canvasGO.transform, "Puntaje: 0", new Vector2(0, -50));
        instructionText = CreateText(canvasGO.transform, "Toca los cubos del color: ", new Vector2(0, 50));
        timerText = CreateText(canvasGO.transform, "Tiempo: " + levelTime, new Vector2(0, 100));
    }

    TMP_Text CreateText(Transform parent, string content, Vector2 pos)
    {
        GameObject textGO = new GameObject("Text");
        textGO.transform.SetParent(parent);
        TMP_Text text = textGO.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = 36;
        text.color = Color.black;
        text.alignment = TextAlignmentOptions.Center;
        RectTransform rect = text.GetComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(600, 100);
        return text;
    }

    void SpawnCube()
    {
        Vector3 pos = new Vector3(Random.Range(-3f, 3f), 5f, Random.Range(-3f, 3f));
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.transform.position = pos;
        cube.transform.localScale = Vector3.one * 0.8f;

        Color randomColor = colors[Random.Range(0, colors.Length)];
        cube.GetComponent<Renderer>().material.color = randomColor;

        cube.AddComponent<Rigidbody>();
        cube.AddComponent<BoxCollider>();

        CubeHandler handler = cube.AddComponent<CubeHandler>();
        handler.Init(this, randomColor);

        reactionStartTime = Time.time;
    }

    void ChangeTargetColor()
    {
        Color color = colors[Random.Range(0, colors.Length)];
        targetColor = ColorUtility.ToHtmlStringRGB(color);
        instructionText.text = "Toca los cubos del color: <color=#" + targetColor + ">?</color>";
    }

    public void CubeClicked(Color clickedColor, GameObject cube)
    {
        string clickedHex = ColorUtility.ToHtmlStringRGB(clickedColor);
        if (clickedHex == targetColor)
        {
            score++;
            float reactionTime = Time.time - reactionStartTime;
            reactionTimes.Add(reactionTime);
            totalCorrect++;
        }
        else
        {
            score--;
            totalErrors++;
        }
        scoreText.text = "Puntaje: " + score;
        Destroy(cube);
    }

    void EndLevel()
    {
        float avgReactionTime = reactionTimes.Count > 0
            ? Mathf.Round((reactionTimes.Sum() / reactionTimes.Count) * 1000f) / 1000f
            : 0f;

        Debug.Log("Juego finalizado");
        Debug.Log("Puntaje final: " + score);
        Debug.Log("Aciertos: " + totalCorrect);
        Debug.Log("Errores: " + totalErrors);
        Debug.Log("Promedio de reacción: " + avgReactionTime + " segundos");
    }
}

public class CubeHandler : MonoBehaviour
{
    private AttentionTestGame gameManager;
    private Color myColor;

    public void Init(AttentionTestGame manager, Color color)
    {
        gameManager = manager;
        myColor = color;
    }

    void OnMouseDown()
    {
        gameManager.CubeClicked(myColor, gameObject);
    }
}
