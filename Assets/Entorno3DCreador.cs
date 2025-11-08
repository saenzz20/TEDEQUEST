using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entorno3DCreador : MonoBehaviour
{
    public AudioClip musicaFondo;
    private AudioSource audioMusica;

    void Start()
    {
        PosicionarCamaraManual();
        CrearPlataformaCircular();
        RenderSettings.ambientLight = new Color(0.2f, 0.2f, 0.2f);
        Camera.main.backgroundColor = Color.black; // Fondo oscuro tipo espacio
        CrearFondoEstrellado();
        CrearLucesEspaciales();
        CrearNiebla();
        CrearAuroraColorida();
        CrearPlanetas();
        CrearNebulosas();
        audioMusica = gameObject.AddComponent<AudioSource>();
        audioMusica.clip = musicaFondo;
        audioMusica.loop = true; // para que la música se repita
        audioMusica.volume = 0.5f; // ajusta según prefieras
        audioMusica.Play();
    }
    void Update()
    {
        if (GameObject.Find("EstrellasFondo"))
        {
            GameObject.Find("EstrellasFondo").transform.position = Camera.main.transform.position;
        }
    }

    void CrearPlataformaCircular()
    {
        GameObject plataforma = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        plataforma.name = "PlataformaCircular";

        // Posición frente al jugador, un poco abajo
        Vector3 basePos = Camera.main.transform.position + Camera.main.transform.forward * 3.5f + Vector3.down * 1.2f;
        plataforma.transform.position = basePos;

        // Escala GRANDE asegurada
        plataforma.transform.localScale = new Vector3(12f, 0.2f, 12f); // X y Z grandes, Y es grosor

        // Color gris oscuro como en la imagen
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.25f, 0.25f, 0.25f);
        plataforma.GetComponent<Renderer>().material = mat;
    }

    void CrearLucesEspaciales()
    {
        // Luz blanca central como luz de estrella
        GameObject luzCentral = new GameObject("LuzCentral");
        Light lCentral = luzCentral.AddComponent<Light>();
        lCentral.type = LightType.Directional;
        lCentral.intensity = 1.5f;
        lCentral.color = Color.white;
        luzCentral.transform.rotation = Quaternion.Euler(45f, 30f, 0f);

        // Luz cálida lateral (naranja)
        GameObject luzNaranja = new GameObject("LuzNaranja");
        Light lNaranja = luzNaranja.AddComponent<Light>();
        lNaranja.type = LightType.Point;
        lNaranja.range = 20f;
        lNaranja.intensity = 1.2f;
        lNaranja.color = new Color(1f, 0.5f, 0.1f);
        luzNaranja.transform.position = Camera.main.transform.position + new Vector3(5f, 4f, 3f);

        // Luz fría lateral (azulada)
        GameObject luzAzul = new GameObject("LuzAzul");
        Light lAzul = luzAzul.AddComponent<Light>();
        lAzul.type = LightType.Point;
        lAzul.range = 20f;
        lAzul.intensity = 1.2f;
        lAzul.color = new Color(0.2f, 0.8f, 1f);
        luzAzul.transform.position = Camera.main.transform.position + new Vector3(-5f, 4f, 2f);

        // Luz trasera débil para contorno
        GameObject luzFondo = new GameObject("LuzFondo");
        Light lFondo = luzFondo.AddComponent<Light>();
        lFondo.type = LightType.Point;
        lFondo.range = 30f;
        lFondo.intensity = 0.5f;
        lFondo.color = Color.gray;
        luzFondo.transform.position = Camera.main.transform.position + new Vector3(0, 3f, -5f);
    }

    void CrearFondoEstrellado()
    {
        GameObject estrellas = new GameObject("EstrellasFondo");
        var ps = estrellas.AddComponent<ParticleSystem>();

        // === MAIN ===
        var main = ps.main;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.25f);
        main.startColor = new Color(1f, 1f, 1f, 1f); // blanco pleno
        main.startLifetime = Mathf.Infinity;
        main.maxParticles = 800;
        main.loop = true;
        main.duration = 999f;

        // === EMISSION ===
        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] {
        new ParticleSystem.Burst(0f, 800)
    });

        // === SHAPE ===
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 35f;

        // === COLOR OVER LIFETIME (parpadeo) ===
        var colorOverLife = ps.colorOverLifetime;
        colorOverLife.enabled = true;
        Gradient grad = new Gradient();
        grad.SetKeys(
            new GradientColorKey[] {
            new GradientColorKey(Color.white, 0.0f),
            new GradientColorKey(new Color(1f, 1f, 1f, 0.5f), 0.5f),
            new GradientColorKey(Color.white, 1.0f)
            },
            new GradientAlphaKey[] {
            new GradientAlphaKey(0.0f, 0.0f),
            new GradientAlphaKey(0.9f, 0.5f),
            new GradientAlphaKey(0.1f, 1.0f)
            }
        );
        colorOverLife.color = new ParticleSystem.MinMaxGradient(grad);

        // === SIZE OVER LIFETIME (parpadeo suave) ===
        var sizeOverLife = ps.sizeOverLifetime;
        sizeOverLife.enabled = true;
        AnimationCurve curve = new AnimationCurve();
        curve.AddKey(0f, 0.5f);
        curve.AddKey(0.5f, 1f);
        curve.AddKey(1f, 0.5f);
        sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, curve);

        // === NOISE (movimiento suave flotante) ===
        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.3f;
        noise.frequency = 0.15f;
        noise.scrollSpeed = 0.05f;

        // === RENDERER ===
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        Shader urpShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        Material auroraMat = new Material(urpShader);
        auroraMat.SetFloat("_Surface", 1); // Alpha
        auroraMat.SetColor("_BaseColor", new Color(0.5f, 0.8f, 1f, 0.5f));
        auroraMat.renderQueue = 3000; // Transparent


        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sortingOrder = -5;

        // Fondo de cámara y ambiente
        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = Color.black;
        RenderSettings.ambientLight = new Color(0.1f, 0.1f, 0.1f);

        // Posicionarlo en el centro de la escena
        estrellas.transform.position = Camera.main.transform.position;
        ps.Play();
        Debug.Log("Estrellas generadas: " + ps.particleCount);
    }
    void CrearNiebla()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = new Color(0.02f, 0.02f, 0.05f); // azul oscuro
        RenderSettings.fogDensity = 0.01f;
    }

    void CrearAuroraColorida()
    {
        GameObject aurora = new GameObject("AuroraColorida");
        var ps = aurora.AddComponent<ParticleSystem>();

        var shapeModule = ps.shape;
        shapeModule.shapeType = ParticleSystemShapeType.ConeVolume;
        shapeModule.angle = 15f;
        shapeModule.radius = 3f;
        shapeModule.length = 6f;

        var emission = ps.emission;
        emission.rateOverTime = 2f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.ConeVolume;
        shape.angle = 25f;
        shape.radius = 5f;
        shape.length = 8f;

        // Color dinámico con gradiente
        var colorOverLife = ps.colorOverLifetime;
        colorOverLife.enabled = true;
        Gradient grad = new Gradient();
        grad.SetKeys(
            new GradientColorKey[] {
            new GradientColorKey(new Color(0.2f, 0.8f, 1f), 0f),
            new GradientColorKey(new Color(0.7f, 0.2f, 1f), 1f)
            },
            new GradientAlphaKey[] {
            new GradientAlphaKey(0f, 0f),
            new GradientAlphaKey(0.7f, 0.5f),
            new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLife.color = new ParticleSystem.MinMaxGradient(grad);

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.material = new Material(Shader.Find("Particles/Standard Unlit"));
        renderer.renderMode = ParticleSystemRenderMode.Billboard;

        aurora.transform.position = Camera.main.transform.position + Camera.main.transform.forward * 10f + Vector3.up * 2f;
        ps.Play();
    }
    void CrearPlanetas()
    {
        Vector3 basePos = Camera.main.transform.position + Camera.main.transform.forward * 3.5f + Vector3.down * 1.2f;

        // Planeta azul con anillo
        CrearPlanetaConAnillo(basePos + new Vector3(-3f, 1.3f, 6f), 0.6f, new Color(0.3f, 0.6f, 1f));

        // Planeta naranja con anillo
        CrearPlanetaConAnillo(basePos + new Vector3(3f, 1.4f, 6f), 0.65f, new Color(1f, 0.6f, 0.2f));

        // Otros planetas decorativos sin anillo
        CrearPlaneta(basePos + new Vector3(-6f, 2.2f, 10f), 0.45f, new Color(0.6f, 0.2f, 0.8f)); // púrpura
        CrearPlaneta(basePos + new Vector3(6f, 2f, 10f), 0.5f, new Color(0.2f, 1f, 0.6f));       // verde agua
        CrearPlaneta(basePos + new Vector3(0f, 2.5f, 12f), 0.55f, new Color(1f, 1f, 0.4f));      // amarillo
    }
    void CrearPlaneta(Vector3 posicion, float escala, Color color)
    {
        GameObject planeta = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        planeta.name = "Planeta";
        planeta.transform.position = posicion;
        planeta.transform.localScale = Vector3.one * escala;

        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.EnableKeyword("_EMISSION");
        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        mat.SetColor("_EmissionColor", color * 1.2f); // Intensidad del brillo
        planeta.GetComponent<Renderer>().material = mat;
    }

    void CrearPlanetaConAnillo(Vector3 posicion, float escala, Color color)
    {
        GameObject planeta = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        planeta.name = "PlanetaConAnillo";
        planeta.transform.position = posicion;
        planeta.transform.localScale = Vector3.one * escala;

        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.EnableKeyword("_EMISSION");
        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        mat.SetColor("_EmissionColor", color * 1.2f); // Intensidad del brillo
        planeta.GetComponent<Renderer>().material = mat;

        // Crear anillo
        GameObject anillo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        anillo.name = "Anillo";
        anillo.transform.position = posicion;
        anillo.transform.localScale = new Vector3(escala * 2f, 0.01f, escala * 2f);
        anillo.transform.Rotate(90f, 0f, 0f);

        Material anilloMat = new Material(Shader.Find("Standard"));
        anilloMat.color = new Color(1f, 1f, 1f, 0.3f);
        anilloMat.SetFloat("_Mode", 3);
        anilloMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        anilloMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        anilloMat.SetInt("_ZWrite", 0);
        anilloMat.DisableKeyword("_ALPHATEST_ON");
        anilloMat.EnableKeyword("_ALPHABLEND_ON");
        anilloMat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        anilloMat.renderQueue = 3000;
        anilloMat.EnableKeyword("_EMISSION");
        anilloMat.SetColor("_EmissionColor", new Color(1f, 1f, 1f, 0.5f));

        anillo.GetComponent<Renderer>().material = anilloMat;
    }
void CrearPlanetaDecorativoConAnillo(Vector3 posicion, float escala, Color color)
{
    GameObject planeta = GameObject.CreatePrimitive(PrimitiveType.Sphere);
    planeta.name = "PlanetaDecorativo";
    planeta.transform.position = posicion;
    planeta.transform.localScale = Vector3.one * escala;

    // Material con brillo
    Material mat = new Material(Shader.Find("Standard"));
    mat.color = color;
    mat.EnableKeyword("_EMISSION");
    mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
    mat.SetColor("_EmissionColor", color * 1.2f);
    planeta.GetComponent<Renderer>().material = mat;

    // Crear anillo con rotación aleatoria
    GameObject anillo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
    anillo.name = "AnilloDecorativo";
    anillo.transform.position = posicion;
    float factor = Random.Range(1.8f, 2.5f);
    anillo.transform.localScale = new Vector3(escala * factor, 0.01f, escala * factor);

    // Rotación aleatoria
    anillo.transform.rotation = Quaternion.Euler(Random.Range(20f, 70f), Random.Range(0f, 360f), Random.Range(20f, 70f));

    // Material del anillo con transparencia y brillo
    Material anilloMat = new Material(Shader.Find("Standard"));
    anilloMat.color = new Color(1f, 1f, 1f, 0.3f);
    anilloMat.SetFloat("_Mode", 3);
    anilloMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
    anilloMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
    anilloMat.SetInt("_ZWrite", 0);
    anilloMat.DisableKeyword("_ALPHATEST_ON");
    anilloMat.EnableKeyword("_ALPHABLEND_ON");
    anilloMat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
    anilloMat.renderQueue = 3000;
    anilloMat.EnableKeyword("_EMISSION");
    anilloMat.SetColor("_EmissionColor", new Color(1f, 1f, 1f) * 0.4f);
    anillo.GetComponent<Renderer>().material = anilloMat;
}

    void CrearAnillo(GameObject planeta, float escala, Color color)
    {
        GameObject anillo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        anillo.name = planeta.name + "_Anillo";
        anillo.transform.parent = planeta.transform;
        anillo.transform.localPosition = Vector3.zero;
        anillo.transform.localScale = new Vector3(escala * 1.3f, 0.002f, escala * 1.3f);
        anillo.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color * 0.5f;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", color * 0.3f);
        mat.SetFloat("_Glossiness", 0.3f);
        anillo.GetComponent<Renderer>().material = mat;
    }

    public class RotarPlaneta : MonoBehaviour
    {
        void Update()
        {
            if (GameObject.Find("EstrellasFondo"))
            {
                GameObject.Find("EstrellasFondo").transform.position = Camera.main.transform.position;
            }

            // Rotar todos los planetas
            foreach (var planeta in GameObject.FindGameObjectsWithTag("Planeta"))
            {
                planeta.transform.Rotate(Vector3.up * 10f * Time.deltaTime, Space.Self);
                var anillo = planeta.transform.Find("Anillo");
                if (anillo != null)
                {
                    anillo.Rotate(Vector3.up * 20f * Time.deltaTime, Space.Self);
                }
            }
        }

    }

    void CrearNebulosas()
    {
        GameObject nebulosa = new GameObject("NebulosaGalactica");
        var ps = nebulosa.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.startSpeed = 0f;
        main.startLifetime = Mathf.Infinity;
        main.startSize = new ParticleSystem.MinMaxCurve(6f, 10f);
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(0.4f, 0.1f, 0.7f, 0.15f), // púrpura
            new Color(0.2f, 0.6f, 1f, 0.15f)   // celeste
        );
        main.maxParticles = 10;
        main.loop = true;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] {
        new ParticleSystem.Burst(0f, 10)
    });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 25f;

        var sizeOverLife = ps.sizeOverLifetime;
        sizeOverLife.enabled = true;
        AnimationCurve curve = new AnimationCurve();
        curve.AddKey(0f, 0.2f);
        curve.AddKey(0.5f, 1f);
        curve.AddKey(1f, 0.2f);
        sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, curve);

        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 1f;
        noise.frequency = 0.05f;
        noise.scrollSpeed = 0.02f;

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.material = new Material(Shader.Find("Particles/Standard Unlit"));
        renderer.material.SetColor("_Color", new Color(1f, 1f, 1f, 0.2f));
        renderer.renderMode = ParticleSystemRenderMode.Billboard;

        nebulosa.transform.position = Camera.main.transform.position;
        ps.Play();
    }
    void PosicionarCamaraManual()
    {
        Camera.main.transform.position = new Vector3(-956.7f, -282.03f, -8f);
        Camera.main.transform.rotation = Quaternion.Euler(17f, 0f, 0f);
    }


}
