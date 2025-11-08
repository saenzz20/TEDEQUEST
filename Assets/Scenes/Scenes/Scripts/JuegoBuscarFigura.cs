using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class JuegoBuscarFigura : MonoBehaviour
{
    public Canvas canvas;
    public Text mensajeUI;

    private struct FiguraInfo
    {
        public string nombre;
        public Color color;

        public FiguraInfo(string nombre, Color color)
        {
            this.nombre = nombre;
            this.color = color;
        }
    }

    private Dictionary<GameObject, FiguraInfo> figuras = new Dictionary<GameObject, FiguraInfo>();
    private List<FiguraInfo> listaObjetivos = new List<FiguraInfo>();
    private int indiceActual = 0;
    private bool juegoCompletado = false;

    private string figuraObjetivo;
    private Color colorObjetivo;

    private float tiempoPorFigura = 35f;
    private float tiempoRestante;

    void Start()
    {
        // Lista de figuras a encontrar
        listaObjetivos.Add(new FiguraInfo("Círculo", Color.red));
        listaObjetivos.Add(new FiguraInfo("Cuadrado", Color.green));
        listaObjetivos.Add(new FiguraInfo("Capsula", Color.blue));
        listaObjetivos.Add(new FiguraInfo("Cilindro", Color.yellow));
        listaObjetivos.Add(new FiguraInfo("Esfera", Color.magenta));

        // Crear figuras objetivo
        foreach (var objetivo in listaObjetivos)
        {
            Vector3 posicion = GenerarPosicionAleatoria();
            CrearFigura(objetivo.nombre, posicion, objetivo.color);
        }

        // Crear figuras distractoras
        CrearFigura("Círculo", GenerarPosicionAleatoria(), Color.green);
        CrearFigura("Cuadrado", GenerarPosicionAleatoria(), Color.red);
        CrearFigura("Esfera", GenerarPosicionAleatoria(), Color.blue);

        // Iniciar
        ActualizarObjetivo();
        tiempoRestante = tiempoPorFigura;
    }

    void CrearFigura(string nombre, Vector3 posicion, Color color)
    {
        GameObject figura;

        switch (nombre)
        {
            case "Círculo": figura = GameObject.CreatePrimitive(PrimitiveType.Sphere); break;
            case "Cuadrado": figura = GameObject.CreatePrimitive(PrimitiveType.Cube); break;
            case "Capsula": figura = GameObject.CreatePrimitive(PrimitiveType.Capsule); break;
            case "Cilindro": figura = GameObject.CreatePrimitive(PrimitiveType.Cylinder); break;
            case "Esfera": figura = GameObject.CreatePrimitive(PrimitiveType.Capsule); break;
            default: figura = GameObject.CreatePrimitive(PrimitiveType.Sphere); break;
        }

        figura.transform.position = posicion;
        figura.transform.localScale = Vector3.one * 0.8f;
        figura.name = nombre;
        figura.tag = "Figura";

        figura.GetComponent<Renderer>().material.color = color;

        // Asegurar colisión con el suelo
        Rigidbody rb = figura.GetComponent<Rigidbody>();
        if (rb == null)
            rb = figura.AddComponent<Rigidbody>();

        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        figuras.Add(figura, new FiguraInfo(nombre, color));
    }

    void Update()
    {
        if (juegoCompletado) return;

        tiempoRestante -= Time.deltaTime;

        foreach (var par in figuras)
        {
            GameObject figura = par.Key;
            FiguraInfo info = par.Value;

            float distancia = Vector3.Distance(Camera.main.transform.position, figura.transform.position);

            if (info.nombre == figuraObjetivo && info.color == colorObjetivo && distancia < 2.5f)
            {
                mensajeUI.text = $"✅ ¡Lo encontraste! Era el {info.nombre}.";
                Destroy(figura);
                figuras.Remove(figura);
                indiceActual++;

                if (indiceActual < listaObjetivos.Count)
                {
                    Invoke(nameof(ActualizarObjetivo), 1.5f);
                    tiempoRestante = tiempoPorFigura;
                }
                else
                {
                    juegoCompletado = true;
                    Invoke(nameof(MostrarMensajeFinal), 2f);
                }

                return;
            }
        }

        if (tiempoRestante <= 0f)
        {
            mensajeUI.text = $"⏰ Tiempo agotado. El {figuraObjetivo} no fue encontrado.";
            indiceActual++;

            if (indiceActual < listaObjetivos.Count)
            {
                Invoke(nameof(ActualizarObjetivo), 2f);
                tiempoRestante = tiempoPorFigura;
            }
            else if (!juegoCompletado)
            {
                juegoCompletado = true;
            }
        }
    }

    void ActualizarObjetivo()
    {
        figuraObjetivo = listaObjetivos[indiceActual].nombre;
        colorObjetivo = listaObjetivos[indiceActual].color;
        mensajeUI.text = $"🔍 Encuentra el {figuraObjetivo} de color {NombreColor(colorObjetivo)}";
    }

    string NombreColor(Color color)
    {
        if (color == Color.red) return "rojo";
        if (color == Color.green) return "verde";
        if (color == Color.blue) return "azul";
        if (color == Color.yellow) return "amarillo";
        if (color == Color.magenta) return "rosado";
        return "desconocido";
    }

    Vector3 GenerarPosicionAleatoria()
    {
        int zona = Random.Range(0, 3);
        float x = 0f, z = 0f;

        switch (zona)
        {
            case 0: x = Random.Range(-10f, 5f); z = Random.Range(-10f, 5f); break; // Salón
            case 1: x = Random.Range(35f, 45f); z = Random.Range(15f, 25f); break; // Cancha
            case 2: x = Random.Range(15f, 20f); z = Random.Range(0f, 5f); break;  // Cerca puerta
        }

        return new Vector3(x, 0.5f, z);
    }
    void MostrarMensajeFinal()
    {
        mensajeUI.text = "🎉 ¡Has terminado! Buen trabajo.";
        Invoke(nameof(LimpiarMensaje), 2f);

    }
    void LimpiarMensaje()
    {
        mensajeUI.text = "";
    }

}
