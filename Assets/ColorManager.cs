using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ColorManager : MonoBehaviour
{

    public List<RegistroEvento> registros = new List<RegistroEvento>();

    public AudioClip fin_juego;
    private AudioSource audioSource;
    public AudioSource musica_fondo;
    public GameObject panelResultados;
    public TextMeshProUGUI textoFinalAciertos;
    public TextMeshProUGUI textoFinalErrores;
    public TextMeshProUGUI textoFinalPrecision;
    public TextMeshProUGUI textoFinalNivel;
    public TextMeshProUGUI textoFinalTiempo;

    private int aciertos = 0;
    private int errores = 0;

    public TextMeshProUGUI textoTiempo;
    public float tiempoRestante = 120f;
    public static bool juegoActivo = true;

    public TextMeshProUGUI textoObjetivo;
    public TextMeshProUGUI textoPuntos;

    public Color colorObjetivo;
    private string nombreColor;
    private int puntos = 0;
    private int nivel = 1;
    private int puntosPorNivel = 5;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        SeleccionarColor();
        ActualizarTextoPuntos();
        InvokeRepeating("ActualizarNivel", 20f, 20f);
    }

    public void SumarPunto(bool correcto, string color)
    {
        if (!juegoActivo) return;

        if (correcto)
        {
            aciertos++;
            puntos++;
            ActualizarTextoPuntos();
            if (puntos % puntosPorNivel == 0)
                ActualizarNivel();
        }
        else
        {
            errores++;
        }

        float tiempoActual = 120f - tiempoRestante; 
        string colorNombre = colorObjetivo.ToString(); 

        registros.Add(new RegistroEvento
        {
            tiempo = tiempoActual,
            colorCubo = colorNombre,
            acierto = correcto
        });

    }

    void ActualizarNivel()
    {
        nivel++;
        SeleccionarColor();
    }

    void ActualizarTextoPuntos()
    {
        textoPuntos.text = "Puntos: " + puntos;
    }

    public void SeleccionarColor()
    {
        Color[] colores = { Color.red, Color.green, Color.blue, Color.yellow };
        string[] nombres = { "rojos", "verdes", "azules", "amarillos" };

        int index = Random.Range(0, colores.Length);
        colorObjetivo = colores[index];
        string nombre = nombres[index];

        Color colorTexto;
        do
        {
            colorTexto = colores[Random.Range(0, colores.Length)];
        } while (colorTexto == colorObjetivo);

        textoObjetivo.text = "¿Puedes atrapar los cubos de color " + nombre + "?";
        textoObjetivo.color = colorTexto;
    }

    public bool EsColorCorrecto(Color colorTocado)
    {
        return colorTocado == colorObjetivo;
    }

    void Update()
    {
        if (juegoActivo)
        {
            tiempoRestante -= Time.deltaTime;
            textoTiempo.text = "Tiempo: " + Mathf.CeilToInt(tiempoRestante).ToString();
            if (tiempoRestante <= 0)
            {
                FinDelJuego();
            }
        }
    }

    void FinDelJuego()
    {
        juegoActivo = false;
        if (musica_fondo != null)
            musica_fondo.Stop();
        if (fin_juego != null && audioSource != null)
            audioSource.PlayOneShot(fin_juego);

        textoTiempo.text = "¡Tiempo terminado!";
        textoObjetivo.text = "Fin del juego";
        CancelInvoke();
        panelResultados.SetActive(true);

        int total = aciertos + errores;
        float precision = total > 0 ? ((float)aciertos / total) * 100f : 0f;

        textoFinalAciertos.text = "Aciertos: " + aciertos;
        textoFinalErrores.text = "Errores: " + errores;
        textoFinalPrecision.text = "Precisión: " + Mathf.RoundToInt(precision) + "%";
        textoFinalNivel.text = "Nivel alcanzado: " + nivel;
        textoFinalTiempo.text = "Tiempo total: 120 segundos";

        string interpretacion = "";
        if (precision >= 80f) interpretacion = "<span style='color:green;'>Excelente nivel de atención sostenida.</span>";
        else if (precision >= 50f) interpretacion = "<span style='color:orange;'>Atención moderada, trabajar concentración.</span>";
        else interpretacion = "<span style='color:red;'>Bajo rendimiento, posible distracción elevada.</span>";

        string ruta = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop) + "/Reporte_AtraparCubos.html";

        string tablaEventos = "";
        foreach (var r in registros)
        {
            string color = $"<span style='color:{(r.acierto ? "green" : "red")}'>{(r.acierto ? "✔️" : "❌")}</span>";
            tablaEventos += $"<tr><td>{r.tiempo:F1}s</td><td>{r.colorCubo}</td><td>{color}</td></tr>";
        }

        string html = $@"
<html>
<head>
    <meta charset='UTF-8'>
    <title>Informe - Atrapar Cubos</title>
    <style>
        body {{ font-family: Arial; margin: 40px; }}
        h1, h2 {{ color: #2c3e50; }}
        table {{
            border-collapse: collapse;
            width: 80%;
        }}
        th, td {{
            border: 1px solid #ccc;
            padding: 12px;
            text-align: center;
        }}
        th {{
            background-color: #f5f5f5;
        }}
        .success {{ color: green; }}
        .warning {{ color: orange; }}
        .danger {{ color: red; }}
    </style>
</head>
<body>
    <h1>Informe del juego: Atrapar Cubos</h1>
    <table>
        <tr><th>Métrica</th><th>Resultado</th></tr>
        <tr><td>Aciertos</td><td>{aciertos}</td></tr>
        <tr><td>Errores</td><td>{errores}</td></tr>
        <tr><td>Precisión</td><td>{Mathf.RoundToInt(precision)}%</td></tr>
        <tr><td>Nivel alcanzado</td><td>{nivel}</td></tr>
        <tr><td>Tiempo total</td><td>120 segundos</td></tr>
    </table>
    <h2>Interpretación profesional</h2>
    <p>{interpretacion}</p>
    <h2>Registro de eventos</h2>
    <table>
        <tr><th>Tiempo (s)</th><th>Color tocado</th><th>Resultado</th></tr>
        {tablaEventos}
    </table>
</body>
</html>";

        System.IO.File.WriteAllText(ruta, html);

        Debug.Log("📄 Informe generado: " + ruta);

    }


    [System.Serializable]
    public class RegistroEvento
    {
        public float tiempo;
        public string colorCubo;
        public bool acierto;
    }

    public int ObtenerNivel()
    {
        return nivel;
    }


}
