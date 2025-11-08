using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FiguraGameManager : MonoBehaviour
{
    [HideInInspector] public string nombreJugador;
    [HideInInspector] public string edadJugador;

    private Transform pizarraTransform;

    private Transform camara;
    private int nivelActual = 0;
    private int respuestasCorrectas = 0;
    private int totalNiveles;
    private float tiempoInicio;
    private float tiempoNivelInicio;
    private List<RegistroNivel> registros = new List<RegistroNivel>();

    public void RegistrarDatosJugador(string nombre, string edad)
    {
        nombreJugador = nombre;
        edadJugador = edad;
    }

    public void IniciarJuegoDesdeFormulario()
    {
        tiempoInicio = Time.time;
        nivelActual = 0;
        respuestasCorrectas = 0;
        registros.Clear();

        InicializarNiveles();
        totalNiveles = niveles.Count;
        MostrarNivel(nivelActual);
    }


    private class RegistroNivel
    {
        public int nivel;
        public List<string> secuencia;
        public List<string> opciones;
        public string seleccion;
        public bool esCorrecta;
        public float tiempoRespuesta;
        public string timestamp;
    }

    private class Nivel
    {
        public List<string> tipoFiguras;
        public List<string> opciones;
        public int correctaIndex;
    }

    private List<Nivel> niveles = new List<Nivel>();
    private List<GameObject> objetosEnEscena = new List<GameObject>();

    void Start()
    {
        GameObject ambienteGO = new GameObject("AmbienteManager");
        AmbienteSalaGamer ambiente = ambienteGO.AddComponent<AmbienteSalaGamer>();
        ambiente.CrearAmbiente();

        camara = Camera.main.transform;
        camara.position = new Vector3(0, 1.6f, 3f);
        camara.rotation = Quaternion.Euler(0, 180f, 0);

        tiempoInicio = Time.time;
        nivelActual = 0;
        InicializarNiveles();
        totalNiveles = niveles.Count;

        MostrarNivel(nivelActual);
    }
    void InicializarNiveles()
    {
        niveles.Add(new Nivel
        {
            tipoFiguras = new List<string> { "triangulo", "cuadrado", "pentagono" },
            opciones = new List<string> { "octagono", "hexagono", "circulo" },
            correctaIndex = 1
        });

        niveles.Add(new Nivel
        {
            tipoFiguras = new List<string> { "punto", "dos puntos", "tres puntos" },
            opciones = new List<string> { "triangulo", "cinco puntos", "cuatro puntos" },
            correctaIndex = 2
        });

        niveles.Add(new Nivel
        {
            tipoFiguras = new List<string> { "cuadrado", "hexagono", "octagono" },
            opciones = new List<string> { "doce", "triangulo", "decagono" },
            correctaIndex = 2
        });

        niveles.Add(new Nivel
        {
            tipoFiguras = new List<string> { "punto", "cuadrado", "cuatro puntos" },
            opciones = new List<string> { "seis puntos", "cinco puntos", "pentagono" },
            correctaIndex = 0
        });

        niveles.Add(new Nivel
        {
            tipoFiguras = new List<string> { "linea", "dos puntos", "triangulo" },
            opciones = new List<string> { "cuadrado", "circulo", "cuatro puntos" },
            correctaIndex = 2
        });

        niveles.Add(new Nivel
        {
            tipoFiguras = new List<string> { "triangulo", "punto", "cuadrado" },
            opciones = new List<string> { "hexagono", "pentagono", "tres puntos" },
            correctaIndex = 2
        });



        // NUEVOS NIVELES CON NÚMEROS
        niveles.Add(new Nivel
        {
            tipoFiguras = new List<string> { "uno", "tres", "cinco" },
            opciones = new List<string> { "nueve", "siete", "once" },
            correctaIndex = 1
        });

        niveles.Add(new Nivel
        {
            tipoFiguras = new List<string> { "dos", "cuatro", "seis" },
            opciones = new List<string> { "ocho", "siete", "diez" },
            correctaIndex = 0
        });

        niveles.Add(new Nivel
        {
            tipoFiguras = new List<string> { "uno", "cuatro", "nueve" },
            opciones = new List<string> { "doce", "dieciséis", "trece" },
            correctaIndex = 1
        });

        niveles.Add(new Nivel
        {
            tipoFiguras = new List<string> { "uno", "dos", "cuatro" },
            opciones = new List<string> { "cinco", "seis", "ocho" },
            correctaIndex = 2
        });

        niveles.Add(new Nivel
        {
            tipoFiguras = new List<string> { "uno", "dos", "tres" },
            opciones = new List<string> { "seis", "cinco", "cuatro" },
            correctaIndex = 2
        });

        niveles.Add(new Nivel
        {
            tipoFiguras = new List<string> { "cinco", "diez", "quince" },
            opciones = new List<string> { "veinticinco", "veinte", "dieciocho" },
            correctaIndex = 1
        });

        niveles.Add(new Nivel
        {
            tipoFiguras = new List<string> { "uno", "tres", "seis" },
            opciones = new List<string> { "nueve", "ocho", "diez" },
            correctaIndex = 2
        });

        niveles.Add(new Nivel
        {
            tipoFiguras = new List<string> { "uno", "cuatro", "nueve" },
            opciones = new List<string> { "quince", "diez", "dieciséis" },
            correctaIndex = 2
        });
    }


    void MostrarNivel(int index)
    {
        LimpiarNivelAnterior();
        Vector3 direccion = camara.forward;
        direccion.y = 0;
        direccion.Normalize();

        Vector3 centroVista = camara.position + camara.forward * 2.5f;
        centroVista.y = 1.6f; // altura flotante, más visible

        //CrearPizarra(centroVista);
        MostrarPregunta(centroVista);
        CrearSecuencia(niveles[index].tipoFiguras, centroVista);
        CrearOpciones(niveles[index], centroVista);
        tiempoNivelInicio = Time.time;

    }


    void MostrarPregunta(Vector3 posicionFrontal)
    {
        GameObject textoGO = new GameObject("PreguntaTexto");
        var texto = textoGO.AddComponent<TextMesh>();
        texto.text = "¿Cuál es la siguiente figura?";
        texto.fontSize = 60;
        texto.characterSize = 0.025f;
        texto.anchor = TextAnchor.MiddleCenter;
        texto.color = Color.white;
        textoGO.transform.position = posicionFrontal + new Vector3(0, 0.75f, 0.3f);
        textoGO.transform.LookAt(camara);
        textoGO.transform.Rotate(0, 180, 0);
        objetosEnEscena.Add(textoGO);
    }

    void CrearSecuencia(List<string> secuencia, Vector3 basePos)
    {
        float y = 0.3f;
        float separacion = 1.0f;

        for (int i = 0; i < secuencia.Count; i++)
        {
            Vector3 posicion = basePos + (Camera.main.transform.right * (i - (secuencia.Count - 1) / 2f) * separacion);
            posicion.y += y;

            GameObject figura = CrearFigura(secuencia[i], posicion, 0.2f);
            objetosEnEscena.Add(figura);
        }
    }
    void CrearOpciones(Nivel nivel, Vector3 basePos)
    {
        string[] letras = { "A)", "B)", "C)" };
        float y = -0.5f;
        float separacion = 1.2f;

        for (int i = 0; i < nivel.opciones.Count; i++)
        {
            bool esCorrecta = (i == nivel.correctaIndex);
            Vector3 posicion = basePos + (Camera.main.transform.right * (i - 1) * separacion);
            posicion.y += y;

            GameObject figura = CrearFiguraInteractiva(letras[i], nivel.opciones[i], posicion, 0.2f, esCorrecta);
            objetosEnEscena.Add(figura);
        }
    }
    GameObject CrearFigura(string tipo, Vector3 posicion, float escala)
    {
        GameObject figura = null;

        string[] figurasComoTexto = {
        "uno", "dos", "tres", "cuatro", "cinco", "seis", "siete",
        "ocho", "nueve", "diez", "once", "doce", "trece", "catorce", "quince",
        "dieciséis", "veinticinco", "veinte", "dieciocho"
    };

        if (System.Array.Exists(figurasComoTexto, x => x == tipo.ToLower()))
        {
            figura = new GameObject("TextoFigura");
            var texto = figura.AddComponent<TextMesh>();
            texto.text = ConvertirANumero(tipo);  // << Aquí se convierte a número
            texto.fontSize = 80;
            texto.characterSize = 0.02f;
            texto.color = Color.blue;
            texto.anchor = TextAnchor.MiddleCenter;
        }
        else
        {
            switch (tipo.ToLower())
            {
                case "punto":
                    figura = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    figura.transform.localScale = Vector3.one * escala * 0.3f;
                    break;

                case "dos puntos":
                    figura = new GameObject("DosPuntos");
                    GameObject p1 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    GameObject p2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    p1.transform.parent = figura.transform;
                    p2.transform.parent = figura.transform;
                    p1.transform.localPosition = new Vector3(-0.15f, 0, 0);
                    p2.transform.localPosition = new Vector3(0.15f, 0, 0);
                    p1.transform.localScale = p2.transform.localScale = Vector3.one * escala * 0.3f;
                    break;

                case "tres puntos":
                case "cuatro puntos":
                case "cinco puntos":
                case "seis puntos":
                case "siete puntos":
                case "ocho puntos":
                case "nueve puntos":
                case "diez puntos":
                    int cantidad = tipo.Contains("tres") ? 3 :
                                   tipo.Contains("cuatro") ? 4 :
                                   tipo.Contains("cinco") ? 5 :
                                   tipo.Contains("seis") ? 6 :
                                   tipo.Contains("siete") ? 7 :
                                   tipo.Contains("ocho") ? 8 :
                                   tipo.Contains("nueve") ? 9 : 10;

                    figura = new GameObject(cantidad + "Puntos");
                    for (int i = 0; i < cantidad; i++)
                    {
                        GameObject punto = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        punto.transform.parent = figura.transform;
                        float angle = (360f / cantidad) * i * Mathf.Deg2Rad;
                        punto.transform.localPosition = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * 0.2f;
                        punto.transform.localScale = Vector3.one * escala * 0.2f;
                    }
                    break;

                case "triangulo":
                case "cuadrado":
                case "pentagono":
                case "hexagono":
                case "octagono":
                case "decagono":
                    int lados = tipo.Contains("triangulo") ? 3 :
                                tipo.Contains("cuadrado") ? 4 :
                                tipo.Contains("pentagono") ? 5 :
                                tipo.Contains("hexagono") ? 6 :
                                tipo.Contains("octagono") ? 8 : 10;

                    figura = new GameObject(tipo);
                    LineRenderer lr = figura.AddComponent<LineRenderer>();
                    lr.useWorldSpace = false;
                    lr.loop = true;
                    lr.positionCount = lados;
                    lr.widthMultiplier = 0.05f;
                    for (int i = 0; i < lados; i++)
                    {
                        float angle = 2 * Mathf.PI * i / lados;
                        Vector3 point = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * escala;
                        lr.SetPosition(i, point);
                    }
                    break;

                case "linea":
                    figura = new GameObject("Linea");
                    LineRenderer line = figura.AddComponent<LineRenderer>();
                    line.useWorldSpace = false;
                    line.positionCount = 2;
                    line.widthMultiplier = 0.05f;
                    line.SetPosition(0, new Vector3(-0.3f, 0, 0));
                    line.SetPosition(1, new Vector3(0.3f, 0, 0));
                    break;

                default:
                    figura = new GameObject("TextoDesconocido");
                    var texto = figura.AddComponent<TextMesh>();
                    texto.text = tipo;
                    texto.fontSize = 60;
                    texto.characterSize = 0.02f;
                    texto.color = Color.magenta;
                    texto.anchor = TextAnchor.MiddleCenter;
                    break;
            }
        }

        figura.transform.position = posicion;

        figura.transform.rotation = Quaternion.LookRotation(Camera.main.transform.forward);

        return figura;

    }
    string ConvertirANumero(string palabra)
    {
        Dictionary<string, string> mapa = new Dictionary<string, string>()
    {
        { "uno", "1" }, { "dos", "2" }, { "tres", "3" }, { "cuatro", "4" },
        { "cinco", "5" }, { "seis", "6" }, { "siete", "7" }, { "ocho", "8" },
        { "nueve", "9" }, { "diez", "10" }, { "once", "11" }, { "doce", "12" },
        { "trece", "13" }, { "catorce", "14" }, { "quince", "15" },
        { "dieciséis", "16" }, { "dieciocho", "18" }, { "veinte", "20" },
        { "veinticinco", "25" }
    };

        palabra = palabra.ToLower();
        return mapa.ContainsKey(palabra) ? mapa[palabra] : palabra;
    }



    GameObject CrearFiguraInteractiva(string etiqueta, string tipo, Vector3 posicion, float escala, bool esCorrecta)
    {
        GameObject figura = CrearFigura(tipo, posicion, escala);
        var clickable = figura.AddComponent<FiguraClickable>();
        clickable.esCorrecta = esCorrecta;
        clickable.gameManager = this;
        clickable.interactuable = true;
        figura.AddComponent<BoxCollider>();

        GameObject textoGO = new GameObject("Etiqueta" + etiqueta);
        var texto = textoGO.AddComponent<TextMesh>();
        texto.text = etiqueta;
        texto.fontSize = 50;
        texto.characterSize = 0.02f;
        texto.anchor = TextAnchor.MiddleCenter;
        texto.color = Color.white;
        textoGO.transform.position = posicion + new Vector3(0, 0.3f, 0);
        textoGO.transform.rotation = Quaternion.LookRotation(camara.forward);
        objetosEnEscena.Add(textoGO);
        return figura;
    }

    public void RegistrarRespuesta(bool correcta)
    {
        float tiempoRespuesta = Time.time - tiempoNivelInicio;

        Nivel nivel = niveles[nivelActual];

        string seleccionElegida = "";
        if (correcta)
        {
            seleccionElegida = nivel.opciones[nivel.correctaIndex];
        }
        else
        {
            seleccionElegida = "Otra";
        }

        RegistroNivel registro = new RegistroNivel
        {
            nivel = nivelActual + 1,
            secuencia = new List<string>(nivel.tipoFiguras),
            opciones = new List<string>(nivel.opciones),
            seleccion = seleccionElegida,
            esCorrecta = correcta,
            tiempoRespuesta = tiempoRespuesta,
            timestamp = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };

        registros.Add(registro);

        if (correcta) respuestasCorrectas++;
        nivelActual++;

        if (nivelActual >= totalNiveles)
        {
            LimpiarNivelAnterior();
            GuardarInformeHTML();
            MostrarEvaluacionFinal();
        }
        else
        {
            MostrarNivel(nivelActual);
        }
    }
    void GuardarInformeHTML()
    {
        string nombreArchivo = $"Informe_{System.DateTime.Now:yyyyMMdd_HHmmss}.html";
        string ruta = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop) + "/" + nombreArchivo;

        System.Text.StringBuilder html = new System.Text.StringBuilder();

        html.AppendLine("<!DOCTYPE html>");
        html.AppendLine("<html lang='es'><head><meta charset='UTF-8'>");
        html.AppendLine("<title>Informe del Juego</title>");
        html.AppendLine("<style>");
        html.AppendLine("body { font-family: Arial, sans-serif; padding: 20px; background-color: #f4f4f4; }");
        html.AppendLine("h1 { color: #333; }");
        html.AppendLine("table { border-collapse: collapse; width: 100%; margin-top: 20px; background-color: #fff; }");
        html.AppendLine("th, td { border: 1px solid #ccc; padding: 10px; text-align: center; }");
        html.AppendLine("th { background-color: #007BFF; color: white; }");
        html.AppendLine("tr:nth-child(even) { background-color: #f2f2f2; }");
        html.AppendLine(".correcto { color: green; font-weight: bold; }");
        html.AppendLine(".incorrecto { color: red; font-weight: bold; }");
        html.AppendLine("</style>");
        html.AppendLine("</head><body>");
        html.AppendLine("<h1>Informe del Juego de Secuencia de Figuras</h1>");
        html.AppendLine($"<p>Fecha: {System.DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>");

        html.AppendLine("<table>");
        html.AppendLine("<tr><th>Nivel</th><th>Secuencia</th><th>Opciones</th><th>Selección</th><th>Resultado</th><th>Tiempo (s)</th><th>Marca de Tiempo</th></tr>");

        html.AppendLine($"<p><strong>Nombre del niño:</strong> {nombreJugador}</p>");
        html.AppendLine($"<p><strong>Edad:</strong> {edadJugador}</p>");


        foreach (var r in registros)
        {
            string secuencia = string.Join(" ? ", r.secuencia);
            string opciones = string.Join(" / ", r.opciones);
            string resultado = r.esCorrecta ? "<span class='correcto'>Correcto</span>" : "<span class='incorrecto'>Incorrecto</span>";

            html.AppendLine($"<tr><td>{r.nivel}</td><td>{secuencia}</td><td>{opciones}</td><td>{r.seleccion}</td><td>{resultado}</td><td>{r.tiempoRespuesta:F2}</td><td>{r.timestamp}</td></tr>");
        }

        html.AppendLine("</table>");

        html.AppendLine("<h2>Resumen Final</h2>");
        html.AppendLine($"<p><strong>Respuestas Correctas:</strong> {respuestasCorrectas}/{totalNiveles}</p>");
        html.AppendLine($"<p><strong>Tiempo Total:</strong> {(Time.time - tiempoInicio):F2} segundos</p>");

        string nivelAtencion = (respuestasCorrectas >= totalNiveles * 0.8f) ? "Alto" :
                               (respuestasCorrectas >= totalNiveles * 0.5f) ? "Medio" : "Bajo";

        html.AppendLine($"<p><strong>Nivel de Atención:</strong> {nivelAtencion}</p>");

        html.AppendLine("</body></html>");

        System.IO.File.WriteAllText(ruta, html.ToString());
        Debug.Log("Informe HTML guardado en: " + ruta);
    }
    void MostrarEvaluacionFinal()
    {
        float tiempoTotal = Time.time - tiempoInicio;
        string nivelAtencion = "";
        if (respuestasCorrectas >= totalNiveles * 0.8f) nivelAtencion = "Alto";
        else if (respuestasCorrectas >= totalNiveles * 0.5f) nivelAtencion = "Medio";
        else nivelAtencion = "Bajo";

        string mensaje = $"Juego completado\nRespuestas correctas: {respuestasCorrectas}/{totalNiveles}\nTiempo total: {tiempoTotal:F2} segundos\nNivel de atención: {nivelAtencion}\n";

        if (nivelAtencion == "Alto") mensaje += "Excelente atención sostenida y razonamiento.";
        else if (nivelAtencion == "Medio") mensaje += "Atención moderada, se recomienda trabajar concentración.";
        else mensaje += "Bajo nivel de atención, revisar estrategias de intervención cognitiva.";

        Vector3 centroVista = camara.position + camara.forward * 2.0f;
        GameObject textoGO = new GameObject("EvaluacionFinal");
        var texto = textoGO.AddComponent<TextMesh>();
        texto.text = mensaje;
        texto.fontSize = 40;
        texto.characterSize = 0.025f;
        texto.anchor = TextAnchor.MiddleCenter;
        texto.color = Color.white;
        textoGO.transform.position = centroVista;
        textoGO.transform.rotation = Quaternion.LookRotation(camara.forward);
        objetosEnEscena.Add(textoGO);
    }
    void LimpiarNivelAnterior()
    {
        foreach (var obj in objetosEnEscena)
        {
            Destroy(obj);
        }
        objetosEnEscena.Clear();
    }
}
