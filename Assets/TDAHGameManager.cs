using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TDAHGameManager : MonoBehaviour
{
    public GameObject cubePrefab;
    public TextMeshProUGUI scoreText, timeText, instructionText, errorText;

    private float juegoInicioTime;
    private float nivelInicioTime;
    private float maxLevelDuration = 20f; // duración máxima por nivel

    private List<float> tiemposPorNivel = new List<float>();
    private List<int> aciertosPorNivel = new List<int>();
    private List<int> erroresPorNivel = new List<int>();

    private bool gameRunning = true;

    private int currentLevel = 1;
    private int maxLevel = 5;
    private int score = 0;
    private int errors = 0;
    private int correctClicks = 0;
    private int requiredCorrectClicks = 3;

    private string currentTargetColor;
    private List<GameObject> activeCubes = new List<GameObject>();
    public List<string> targetColors = new List<string> { "Red", "Green", "Blue" };
    public List<string> distractorColors = new List<string> { "Yellow", "Cyan", "Magenta", "Gray" };

    void Start()
    {
        juegoInicioTime = Time.time;
        nivelInicioTime = Time.time;
        Invoke(nameof(SetupLevel), 0.2f); // Espera 0.2 segundos antes de crear los cubos
        UpdateUI();
    }


    void Update()
    {
        if (!gameRunning) return;

        float tiempoTotal = Time.time - juegoInicioTime;
        if (timeText) timeText.text = "Tiempo: " + Mathf.FloorToInt(tiempoTotal) + "s";

        float tiempoNivel = Time.time - nivelInicioTime;
        if (tiempoNivel >= maxLevelDuration)
        {
            if (currentLevel < maxLevel)
            {
                NextLevel();
            }
            else
            {
                EndGame();
            }
        }
    }

    void SetupLevel()
    {
        ClearCubes();
        correctClicks = 0;
        requiredCorrectClicks = 3 + currentLevel;
        nivelInicioTime = Time.time;

        currentTargetColor = targetColors[Random.Range(0, targetColors.Count)];
        if (instructionText)
            instructionText.text = $"Nivel {currentLevel}: Toca los cubos {TraducirColor(currentTargetColor)} cuando cambien";

        int totalCubes = 9 + currentLevel * 2;
        Vector3 basePosition = Camera.main.transform.position + Camera.main.transform.forward * 3.5f + Vector3.down * 0.5f;

        for (int i = 0; i < totalCubes; i++)
        {
            Vector3 pos = basePosition + new Vector3((i % 5 - 2) * 1.2f, 0f, (i / 5 - 1) * 1.2f);
            GameObject cube = Instantiate(cubePrefab, pos, Quaternion.identity);
            cube.transform.localScale *= Random.Range(0.8f, 1.2f);
            cube.name = "Cube";

            CubeBehavior cb = cube.AddComponent<CubeBehavior>();
            cb.manager = this;
            cb.colorChangeInterval = Mathf.Max(0.5f, 2f - currentLevel * 0.2f); // más rápido en cada nivel

            activeCubes.Add(cube);
        }
    }

    void ClearCubes()
    {
        foreach (GameObject cube in activeCubes)
        {
            Destroy(cube);
        }
        activeCubes.Clear();
    }

    public void AddPoint(bool isCorrect)
    {
        if (!gameRunning || correctClicks >= requiredCorrectClicks) return;

        if (isCorrect)
        {
            score++;
            correctClicks++;
            UpdateUI();

            if (correctClicks >= requiredCorrectClicks)
            {
                if (currentLevel < maxLevel)
                {
                    Invoke(nameof(NextLevel), 1.5f);
                }
                else
                {
                    EndGame();
                }
            }
        }
        else
        {
            errors++;
            UpdateUI();
        }
    }

    void NextLevel()
    {
        float duracionNivel = Time.time - nivelInicioTime;
        tiemposPorNivel.Add(duracionNivel);
        aciertosPorNivel.Add(score - TotalAciertosPrevios());
        erroresPorNivel.Add(errors - TotalErroresPrevios());

        currentLevel++;
        SetupLevel();
    }

    void UpdateUI()
    {
        if (scoreText) scoreText.text = "Aciertos: " + score;
        if (errorText) errorText.text = "Errores: " + errors;
    }

    void EndGame()
    {
        gameRunning = false;
        ClearCubes();

        // Guardar último nivel también
        float duracionNivel = Time.time - nivelInicioTime;
        tiemposPorNivel.Add(duracionNivel);
        aciertosPorNivel.Add(score - TotalAciertosPrevios());
        erroresPorNivel.Add(errors - TotalErroresPrevios());

        float tiempoTotal = Time.time - juegoInicioTime;

        string resumen = $"¡Juego terminado!\nTiempo total: {Mathf.FloorToInt(tiempoTotal)}s\n";
        for (int i = 0; i < currentLevel; i++)
        {
            resumen += $"Nivel {i + 1}: {aciertosPorNivel[i]} aciertos, {erroresPorNivel[i]} errores, {Mathf.FloorToInt(tiemposPorNivel[i])}s\n";
        }

        if (instructionText)
            instructionText.text = resumen;
        GenerarReporteHTML();

    }

    int TotalAciertosPrevios()
    {
        int total = 0;
        foreach (int val in aciertosPorNivel) total += val;
        return total;
    }

    int TotalErroresPrevios()
    {
        int total = 0;
        foreach (int val in erroresPorNivel) total += val;
        return total;
    }

    public string GetCurrentTargetColor() => currentTargetColor;

    public string GetRandomColor()
    {
        List<string> allColors = new List<string>(targetColors);
        allColors.AddRange(distractorColors);
        return allColors[Random.Range(0, allColors.Count)];
    }

    public Color GetColor(string colorName)
    {
        switch (colorName)
        {
            case "Red": return Color.red;
            case "Green": return Color.green;
            case "Blue": return Color.blue;
            case "Yellow": return Color.yellow;
            case "Cyan": return Color.cyan;
            case "Magenta": return Color.magenta;
            case "Gray": return Color.gray;
            default: return Color.white;
        }
    }

    string TraducirColor(string colorIngles)
    {
        switch (colorIngles)
        {
            case "Red": return "rojo";
            case "Green": return "verde";
            case "Blue": return "azul";
            case "Yellow": return "amarillo";
            case "Cyan": return "celeste";
            case "Magenta": return "rosado";
            case "Gray": return "gris";
            default: return colorIngles.ToLower();
        }
    }

    void GenerarReporteHTML()
    {
        string fecha = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string html = "<html><head><meta charset='UTF-8'><title>Reporte Evaluación TDAH</title></head><body>";
        html += $"<h1>Reporte de Evaluación - Juego TDAH</h1>";
        html += $"<p><strong>Fecha:</strong> {fecha}</p>";
        html += $"<p><strong>Duración total del juego:</strong> {Mathf.FloorToInt(Time.time - juegoInicioTime)} segundos</p>";
        html += $"<p><strong>Total de aciertos:</strong> {score}</p>";
        html += $"<p><strong>Total de errores:</strong> {errors}</p>";
        html += "<h2>Resumen por Nivel:</h2><table border='1' cellpadding='6' cellspacing='0'><tr><th>Nivel</th><th>Aciertos</th><th>Errores</th><th>Duración (s)</th></tr>";

        for (int i = 0; i < currentLevel; i++)
        {
            html += $"<tr><td>{i + 1}</td><td>{aciertosPorNivel[i]}</td><td>{erroresPorNivel[i]}</td><td>{Mathf.FloorToInt(tiemposPorNivel[i])}</td></tr>";
        }

        html += "</table><br/>";

        html += "<h3>Interpretación General:</h3><p>Este reporte refleja el desempeño del niño durante la tarea de atención selectiva visual mediante estímulos cambiantes. El número de aciertos, errores y el tiempo de respuesta por nivel permite al psicólogo observar el nivel de impulsividad, atención sostenida y control inhibitorio.</p>";

        html += "<p><strong>Nota:</strong> Este reporte debe ser complementado con observaciones conductuales y otros instrumentos diagnósticos.</p>";

        html += "</body></html>";

        // Ruta del escritorio
        string path = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop) + "/Reporte_TDAH.html";
        System.IO.File.WriteAllText(path, html);
        Debug.Log("Reporte guardado en: " + path);
    }


}
