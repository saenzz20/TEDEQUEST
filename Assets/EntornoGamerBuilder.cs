using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntornoGamerBuilder : MonoBehaviour
{
    void Start()
    {
        CrearPiso();
        CrearTecho();
        CrearParedFondo();
        CrearParedFrontal();
        CrearParedIzquierda();
        CrearParedDerecha();
        CrearColumnasNeon();
        CrearAlfombrasNeon();
        CrearTextoFlotante();
        CrearPantallasArcade();
        CrearLucesAmbientales();
        CrearParticulasFlotantes();
        CrearMaquinasArcade();
        CrearPantallasEnParedes();

        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.05f, 0f, 0.1f); // púrpura oscuro
        RenderSettings.fogDensity = 0.01f;
        RenderSettings.ambientIntensity = 1.0f;

        // Frente a las máquinas arcade del lado izquierdo
        CrearSillaGamer(new Vector3(-12.2f, 0, -8f));
        CrearSillaGamer(new Vector3(-12.2f, 0, -4f));
        CrearSillaGamer(new Vector3(-12.2f, 0, 0f));
        CrearSillaGamer(new Vector3(-12.2f, 0, 4f));
        CrearSillaGamer(new Vector3(-12.2f, 0, 8f));

        // Frente a las máquinas arcade del lado derecho
        CrearSillaGamer(new Vector3(12.2f, 0, -8f));
        CrearSillaGamer(new Vector3(12.2f, 0, -4f));
        CrearSillaGamer(new Vector3(12.2f, 0, 0f));
        CrearSillaGamer(new Vector3(12.2f, 0, 4f));
        CrearSillaGamer(new Vector3(12.2f, 0, 8f));

        CrearMesaConConsola(new Vector3(-10f, 0, 0f));
        CrearMesaConConsola(new Vector3(10f, 0, 4f));

        CrearCartelLED("¡Bienvenido Jugador!", new Vector3(0, 4f, -14f));
        CrearCartelLED("ZONA DE JUEGOS", new Vector3(0, 4f, 0));
        CrearCartelLED("Nivel 1: Atención y concentración", new Vector3(0, 4f, 14f));

    }

    void CrearPiso()
    {
        GameObject piso = GameObject.CreatePrimitive(PrimitiveType.Plane);
        piso.transform.localScale = new Vector3(5, 1, 5);
        piso.GetComponent<Renderer>().material.color = new Color(0.02f, 0.02f, 0.05f); // Muy oscuro
    }

    void CrearTecho()
    {
        GameObject techo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        techo.transform.position = new Vector3(0, 5.5f, 0);
        techo.transform.localScale = new Vector3(30, 1, 30);
        techo.GetComponent<Renderer>().material.color = new Color(0.02f, 0.02f, 0.05f);
    }

    void CrearParedFondo()
    {
        GameObject fondo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fondo.transform.position = new Vector3(0, 2.5f, -15);
        fondo.transform.localScale = new Vector3(30, 6, 1);
        fondo.GetComponent<Renderer>().material.color = new Color(0.1f, 0f, 0.15f); // Morado oscuro
    }

    void CrearParedFrontal()
    {
        GameObject frente = GameObject.CreatePrimitive(PrimitiveType.Cube);
        frente.transform.position = new Vector3(0, 2.5f, 15);
        frente.transform.localScale = new Vector3(30, 6, 1);
        frente.GetComponent<Renderer>().material.color = new Color(0.05f, 0f, 0.1f);
    }

    void CrearParedIzquierda()
    {
        GameObject izquierda = GameObject.CreatePrimitive(PrimitiveType.Cube);
        izquierda.transform.position = new Vector3(-15, 2.5f, 0);
        izquierda.transform.localScale = new Vector3(1, 6, 30);
        izquierda.GetComponent<Renderer>().material.color = new Color(0f, 0.05f, 0.1f);
    }

    void CrearParedDerecha()
    {
        GameObject derecha = GameObject.CreatePrimitive(PrimitiveType.Cube);
        derecha.transform.position = new Vector3(15, 2.5f, 0);
        derecha.transform.localScale = new Vector3(1, 6, 30);
        derecha.GetComponent<Renderer>().material.color = new Color(0f, 0.05f, 0.1f);
    }

    void CrearColumnasNeon()
    {
        float[] posicionesX = { -6f, -3f, 0f, 3f, 6f };
        foreach (float x in posicionesX)
        {
            CrearColumna(new Vector3(x, 1.5f, -12), Color.cyan);
            CrearColumna(new Vector3(x, 1.5f, 12), Color.magenta);
        }
    }

    void CrearColumna(Vector3 posicion, Color color)
    {
        GameObject columna = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        columna.transform.position = posicion;
        columna.transform.localScale = new Vector3(0.3f, 3f, 0.3f);
        columna.GetComponent<Renderer>().material.color = color;
    }

    void CrearAlfombrasNeon()
    {
        float startZ = -10f;
        float endZ = 10f;
        float gap = 2f;

        for (float z = startZ; z <= endZ; z += gap)
        {
            CrearAlfombraFila(new Vector3(-4f, 0.01f, z), new Color(1f, 0f, 1f)); // magenta
            CrearAlfombraFila(new Vector3(0f, 0.01f, z), new Color(0f, 1f, 1f));  // cyan
            CrearAlfombraFila(new Vector3(4f, 0.01f, z), new Color(1f, 0.5f, 0f)); // naranja
        }
    }

    void CrearAlfombraFila(Vector3 posicion, Color color)
    {
        GameObject alfombra = GameObject.CreatePrimitive(PrimitiveType.Cube);
        alfombra.transform.position = posicion;
        alfombra.transform.localScale = new Vector3(1.5f, 0.01f, 1.5f);
        alfombra.GetComponent<Renderer>().material.color = color;
    }

    void CrearTextoFlotante()
    {
        GameObject texto = new GameObject("TextoGamer");
        TextMesh tm = texto.AddComponent<TextMesh>();
        tm.text = "LEVEL 1";
        tm.fontSize = 200;
        tm.characterSize = 0.1f;
        tm.color = Color.green;
        texto.transform.position = new Vector3(0, 4, -10);
        texto.transform.rotation = Quaternion.Euler(0, 180, 0);
    }

    void CrearPantallasArcade()
    {
        for (int i = -1; i <= 1; i++)
        {
            GameObject pantalla = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pantalla.transform.position = new Vector3(i * 5f, 3, -13.8f);
            pantalla.transform.localScale = new Vector3(3f, 2f, 0.2f);
            pantalla.GetComponent<Renderer>().material.color = new Color(0.1f, 0.1f, 0.3f);

            GameObject marco = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marco.transform.position = pantalla.transform.position + new Vector3(0, 0, -0.15f);
            marco.transform.localScale = new Vector3(3.2f, 2.2f, 0.1f);
            marco.GetComponent<Renderer>().material.color = Color.black;
        }
    }

    void CrearLucesAmbientales()
    {
        GameObject luzPrincipal = new GameObject("LuzAmbiente");
        Light l = luzPrincipal.AddComponent<Light>();
        l.type = LightType.Directional;
        l.intensity = 0.4f;
        l.color = Color.white;
        luzPrincipal.transform.rotation = Quaternion.Euler(50, -30, 0);

        CrearLuzNeon(new Vector3(-10, 2, 0), Color.cyan);
        CrearLuzNeon(new Vector3(10, 2, 0), Color.magenta);
        CrearLuzNeon(new Vector3(0, 3, -14), new Color(0.6f, 0.2f, 0.8f));
    }

    void CrearLuzNeon(Vector3 posicion, Color color)
    {
        GameObject luz = new GameObject("LuzNeon");
        Light punto = luz.AddComponent<Light>();
        punto.type = LightType.Point;
        punto.range = 15;
        punto.intensity = 2.5f;
        punto.color = color;
        luz.transform.position = posicion;
    }

    void CrearParticulasFlotantes()
    {
        GameObject sistemaParticulas = new GameObject("ParticulasAmbientales");
        ParticleSystem ps = sistemaParticulas.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startSpeed = 0.1f;
        main.startSize = 0.2f;
        main.startLifetime = 10f;
        main.maxParticles = 100;
        main.loop = true;

        var emission = ps.emission;
        emission.rateOverTime = 5;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(20, 5, 20);

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient grad = new Gradient();
        grad.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.cyan, 0.0f), new GradientColorKey(Color.magenta, 1.0f) },
            new GradientAlphaKey[] { new GradientAlphaKey(0.1f, 0.0f), new GradientAlphaKey(0.2f, 1.0f) }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(grad);

        sistemaParticulas.transform.position = new Vector3(0, 2.5f, 0);
    }

    void CrearMaquinasArcade()
    {
        float[] posicionesZ = { -8f, -4f, 0f, 4f, 8f };

        // Lado izquierdo (pared izquierda)
        foreach (float z in posicionesZ)
        {
            CrearUnaMaquinaArcade(new Vector3(-13.5f, 1f, z), 90);
        }

        // Lado derecho (pared derecha)
        foreach (float z in posicionesZ)
        {
            CrearUnaMaquinaArcade(new Vector3(13.5f, 1f, z), -90);
        }
    }

    void CrearUnaMaquinaArcade(Vector3 posicion, float rotacionY)
    {
        GameObject baseMaquina = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseMaquina.transform.position = posicion;
        baseMaquina.transform.rotation = Quaternion.Euler(0, rotacionY, 0);
        baseMaquina.transform.localScale = new Vector3(1.5f, 2f, 1f);
        baseMaquina.GetComponent<Renderer>().material.color = new Color(0.1f, 0.05f, 0.2f);

        GameObject pantalla = GameObject.CreatePrimitive(PrimitiveType.Quad);
        pantalla.transform.SetParent(baseMaquina.transform);
        pantalla.transform.localPosition = new Vector3(0f, 0.5f, 0.51f);
        pantalla.transform.localRotation = Quaternion.Euler(0, 180, 0);
        pantalla.transform.localScale = new Vector3(1f, 0.6f, 1f);
        pantalla.GetComponent<Renderer>().material.color = Color.cyan;

        GameObject boton1 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        boton1.transform.SetParent(baseMaquina.transform);
        boton1.transform.localPosition = new Vector3(-0.4f, -0.6f, 0.55f);
        boton1.transform.localScale = Vector3.one * 0.15f;
        boton1.GetComponent<Renderer>().material.color = Color.red;

        GameObject boton2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        boton2.transform.SetParent(baseMaquina.transform);
        boton2.transform.localPosition = new Vector3(0.4f, -0.6f, 0.55f);
        boton2.transform.localScale = Vector3.one * 0.15f;
        boton2.GetComponent<Renderer>().material.color = Color.green;

        GameObject palanca = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        palanca.transform.SetParent(baseMaquina.transform);
        palanca.transform.localPosition = new Vector3(0f, -0.4f, 0.55f);
        palanca.transform.localScale = new Vector3(0.05f, 0.3f, 0.05f);
        palanca.GetComponent<Renderer>().material.color = Color.black;

        GameObject mango = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        mango.transform.SetParent(palanca.transform);
        mango.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        mango.transform.localScale = Vector3.one * 0.12f;
        mango.GetComponent<Renderer>().material.color = Color.yellow;
    }

    void CrearPantallasEnParedes()
    {
        float[] posicionesZ = { -8f, -4f, 0f, 4f, 8f };

        foreach (float z in posicionesZ)
        {
            // Pantallas en pared izquierda
            GameObject pantallaIzq = GameObject.CreatePrimitive(PrimitiveType.Quad);
            pantallaIzq.transform.position = new Vector3(-14.95f, 2.5f, z); // Pegada a la pared izquierda
            pantallaIzq.transform.rotation = Quaternion.Euler(0, 90, 0); // Mirando al centro
            pantallaIzq.transform.localScale = new Vector3(3f, 2f, 1f);
            pantallaIzq.GetComponent<Renderer>().material.color = new Color(0.2f, 0.8f, 1f, 1f); // Azul neón

            // Pantallas en pared derecha
            GameObject pantallaDer = GameObject.CreatePrimitive(PrimitiveType.Quad);
            pantallaDer.transform.position = new Vector3(14.95f, 2.5f, z); // Pegada a la pared derecha
            pantallaDer.transform.rotation = Quaternion.Euler(0, -90, 0); // Mirando al centro
            pantallaDer.transform.localScale = new Vector3(3f, 2f, 1f);
            pantallaDer.GetComponent<Renderer>().material.color = new Color(1f, 0.4f, 0.8f, 1f); // Fucsia
        }
    }
    void CrearSillaGamer(Vector3 posicion)
    {
        GameObject silla = new GameObject("SillaGamer");
        silla.transform.position = posicion;

        // Asiento
        GameObject asiento = GameObject.CreatePrimitive(PrimitiveType.Cube);
        asiento.transform.SetParent(silla.transform);
        asiento.transform.localPosition = new Vector3(0, 0.5f, 0);
        asiento.transform.localScale = new Vector3(0.6f, 0.1f, 0.6f);
        asiento.GetComponent<Renderer>().material.color = Color.black;

        // Respaldo
        GameObject respaldo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        respaldo.transform.SetParent(silla.transform);
        respaldo.transform.localPosition = new Vector3(0, 1f, -0.25f);
        respaldo.transform.localScale = new Vector3(0.6f, 1f, 0.1f);
        respaldo.GetComponent<Renderer>().material.color = new Color(0.2f, 0f, 0.3f); // púrpura oscuro

        // Apoyabrazos izquierdo
        GameObject brazoIzq = GameObject.CreatePrimitive(PrimitiveType.Cube);
        brazoIzq.transform.SetParent(silla.transform);
        brazoIzq.transform.localPosition = new Vector3(-0.35f, 0.75f, 0);
        brazoIzq.transform.localScale = new Vector3(0.1f, 0.4f, 0.6f);
        brazoIzq.GetComponent<Renderer>().material.color = Color.gray;

        // Apoyabrazos derecho
        GameObject brazoDer = GameObject.CreatePrimitive(PrimitiveType.Cube);
        brazoDer.transform.SetParent(silla.transform);
        brazoDer.transform.localPosition = new Vector3(0.35f, 0.75f, 0);
        brazoDer.transform.localScale = new Vector3(0.1f, 0.4f, 0.6f);
        brazoDer.GetComponent<Renderer>().material.color = Color.gray;

        // Base
        GameObject baseCentral = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        baseCentral.transform.SetParent(silla.transform);
        baseCentral.transform.localPosition = new Vector3(0, 0.2f, 0);
        baseCentral.transform.localScale = new Vector3(0.1f, 0.4f, 0.1f);
        baseCentral.GetComponent<Renderer>().material.color = Color.black;

        // Ruedas (4)
        float radio = 0.3f;
        for (int i = 0; i < 4; i++)
        {
            float angle = i * Mathf.PI / 2;
            Vector3 offset = new Vector3(Mathf.Cos(angle), -0.1f, Mathf.Sin(angle)) * radio;
            GameObject rueda = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rueda.transform.SetParent(silla.transform);
            rueda.transform.localPosition = offset + new Vector3(0, 0.05f, 0);
            rueda.transform.localScale = Vector3.one * 0.15f;
            rueda.GetComponent<Renderer>().material.color = Color.black;
        }

        silla.transform.LookAt(new Vector3(0, silla.transform.position.y, silla.transform.position.z));
    }
    void CrearMesaConConsola(Vector3 posicion)
    {
        // Mesa
        GameObject mesa = GameObject.CreatePrimitive(PrimitiveType.Cube);
        mesa.transform.position = posicion + new Vector3(0, 0.5f, 0);
        mesa.transform.localScale = new Vector3(1.8f, 0.1f, 1f);
        mesa.GetComponent<Renderer>().material.color = new Color(0.15f, 0.15f, 0.15f);

        // Patas (4)
        Vector3[] patasOffset = {
        new Vector3(0.8f, -0.45f, 0.4f),
        new Vector3(-0.8f, -0.45f, 0.4f),
        new Vector3(0.8f, -0.45f, -0.4f),
        new Vector3(-0.8f, -0.45f, -0.4f)
    };
        foreach (Vector3 offset in patasOffset)
        {
            GameObject pata = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pata.transform.position = posicion + offset;
            pata.transform.localScale = new Vector3(0.1f, 1f, 0.1f);
            pata.GetComponent<Renderer>().material.color = Color.black;
        }

        // Consola
        GameObject consola = GameObject.CreatePrimitive(PrimitiveType.Cube);
        consola.transform.position = posicion + new Vector3(0, 0.7f, 0);
        consola.transform.localScale = new Vector3(0.5f, 0.1f, 0.3f);
        consola.GetComponent<Renderer>().material.color = new Color(0.05f, 0.05f, 0.2f); // azul oscuro

        // Luz LED de consola
        for (int i = 0; i < 3; i++)
        {
            GameObject luz = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            luz.transform.position = consola.transform.position + new Vector3(-0.15f + (i * 0.15f), 0.06f, 0.12f);
            luz.transform.localScale = Vector3.one * 0.04f;
            luz.GetComponent<Renderer>().material.color = i == 0 ? Color.green : (i == 1 ? Color.red : Color.cyan);
        }

        // Control 1 (izquierda)
        GameObject control1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        control1.transform.position = posicion + new Vector3(-0.6f, 0.71f, 0.2f);
        control1.transform.localScale = new Vector3(0.3f, 0.05f, 0.2f);
        control1.GetComponent<Renderer>().material.color = new Color(0.1f, 0.1f, 0.1f);

        GameObject botonA = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        botonA.transform.position = control1.transform.position + new Vector3(0.1f, 0.04f, 0);
        botonA.transform.localScale = Vector3.one * 0.05f;
        botonA.GetComponent<Renderer>().material.color = Color.green;

        // Control 2 (derecha)
        GameObject control2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        control2.transform.position = posicion + new Vector3(0.6f, 0.71f, -0.2f);
        control2.transform.localScale = new Vector3(0.3f, 0.05f, 0.2f);
        control2.GetComponent<Renderer>().material.color = new Color(0.1f, 0.1f, 0.1f);

        GameObject botonB = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        botonB.transform.position = control2.transform.position + new Vector3(-0.1f, 0.04f, 0);
        botonB.transform.localScale = Vector3.one * 0.05f;
        botonB.GetComponent<Renderer>().material.color = Color.red;
    }

    void CrearCartelLED(string mensaje, Vector3 posicion)
    {
        GameObject cartel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cartel.transform.position = posicion;
        cartel.transform.localScale = new Vector3(5f, 1.2f, 0.2f);
        cartel.GetComponent<Renderer>().material.color = new Color(0f, 0f, 0f, 0.8f); // fondo oscuro

        // Texto flotante
        GameObject textoGO = new GameObject("TextoCartel");
        textoGO.transform.SetParent(cartel.transform);
        textoGO.transform.localPosition = new Vector3(0, 0, -0.6f);

        TextMesh texto = textoGO.AddComponent<TextMesh>();
        texto.text = mensaje;
        texto.fontSize = 100;
        texto.characterSize = 0.05f;
        texto.anchor = TextAnchor.MiddleCenter;
        texto.color = Color.cyan;

        textoGO.AddComponent<CartelAnimado>();

    }

}
