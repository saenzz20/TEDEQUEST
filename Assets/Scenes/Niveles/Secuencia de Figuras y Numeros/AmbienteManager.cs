using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AmbienteSalaGamer : MonoBehaviour
{
    public Transform pizarraTransform;
    public AudioClip musicaFondo;
    private AudioSource audioMusica;
    public AudioClip sonidoBienvenida;
    private AudioSource audioSource;

    public void CrearAmbiente()
    {
        GameObject sala = new GameObject("SalaGamer");

        GameObject piso = CrearPiso();
        piso.transform.parent = sala.transform;

        GameObject techo = CrearTecho();
        techo.transform.parent = sala.transform;

        foreach (var pared in CrearParedes())
            pared.transform.parent = sala.transform;

        foreach (var luz in CrearLucesLED())
            luz.transform.parent = sala.transform;

        GameObject pizarra = CrearPizarraEnPared();
        pizarra.transform.parent = sala.transform;
        pizarraTransform = pizarra.transform;



        // Cámara frente a la pizarra
        Transform camara = Camera.main.transform;
        camara.position = new Vector3(0, 1.6f, 3.5f);
        camara.LookAt(pizarra.transform);

        AgregarLucesLED(pizarra);
        CrearPantallaHUD("¡Bienvenido!", new Vector3(0, 2.2f, 1.5f));

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = sonidoBienvenida;
        audioSource.playOnAwake = false;
        audioSource.volume = 0.15f;
        audioSource.Play();

        audioMusica = gameObject.AddComponent<AudioSource>();
        audioMusica.clip = musicaFondo;
        audioMusica.loop = true; // para que la música se repita
        audioMusica.volume = 0.8f; // ajusta según prefieras
        audioMusica.Play();

    }

    GameObject CrearPiso()
    {
        GameObject piso = GameObject.CreatePrimitive(PrimitiveType.Plane);
        piso.transform.localScale = new Vector3(2.5f, 1f, 2.5f);
        piso.transform.position = Vector3.zero;
        piso.name = "PisoGamer";

        piso.GetComponent<Renderer>().material = CrearMaterial(new Color(0.05f, 0.05f, 0.1f)); // negro azulado gamer
        return piso;
    }

    List<GameObject> CrearParedes()
    {
        float alto = 3.5f;
        float largo = 10f;
        float ancho = 10f;
        Color colorPared = new Color(0.1f, 0f, 0.2f);


        List<GameObject> paredes = new List<GameObject>
        {
            CrearPared(new Vector3(0, alto / 2, -ancho / 2), new Vector3(largo, alto, 0.1f), colorPared, "ParedFrontal"),
            CrearPared(new Vector3(0, alto / 2, ancho / 2), new Vector3(largo, alto, 0.1f), colorPared, "ParedTrasera"),
            CrearPared(new Vector3(-largo / 2, alto / 2, 0), new Vector3(0.1f, alto, ancho), colorPared, "ParedIzquierda"),
            CrearPared(new Vector3(largo / 2, alto / 2, 0), new Vector3(0.1f, alto, ancho), colorPared, "ParedDerecha")
        };

        return paredes;
    }

    GameObject CrearPared(Vector3 posicion, Vector3 escala, Color color, string nombre)
    {
        GameObject pared = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pared.transform.position = posicion;
        pared.transform.localScale = escala;
        pared.name = nombre;

        pared.GetComponent<Renderer>().material = CrearMaterial(color);
        return pared;
    }

    GameObject CrearTecho()
    {
        GameObject techo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        techo.transform.localScale = new Vector3(10f, 0.1f, 10f);
        techo.transform.position = new Vector3(0, 3.6f, 0);
        techo.name = "Techo";

        techo.GetComponent<Renderer>().material = CrearMaterial(new Color(0.1f, 0.1f, 0.15f));
        return techo;
    }

    IEnumerator AnimarColorLuz(Light luz, Renderer barraRenderer, float velocidad)
    {
        float t = 0f;
        while (true)
        {
            // Ciclo de colores RGB usando seno para transición suave
            Color color = new Color(
                Mathf.Sin(t) * 0.5f + 0.5f,
                Mathf.Sin(t + 2f) * 0.5f + 0.5f,
                Mathf.Sin(t + 4f) * 0.5f + 0.5f
            );

            luz.color = color;
            barraRenderer.material.color = color;

            t += Time.deltaTime * velocidad;
            yield return null;
        }
    }
    GameObject CrearLuzLED(Vector3 posicion, Color color)
    {
        GameObject luzGO = new GameObject("LuzLED");
        Light luz = luzGO.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.intensity = 2f;
        luz.range = 3f;
        luz.shadows = LightShadows.Soft;
        luzGO.transform.position = posicion;

        // Barrita visual LED
        GameObject barra = GameObject.CreatePrimitive(PrimitiveType.Cube);
        barra.transform.localScale = new Vector3(0.1f, 0.4f, 0.1f);
        barra.transform.position = posicion + new Vector3(0, -0.2f, 0);
        Renderer barraRenderer = barra.GetComponent<Renderer>();
        barraRenderer.material = CrearMaterial(color);
        barra.transform.parent = luzGO.transform;

        // Comenzar animación RGB
        StartCoroutine(AnimarColorLuz(luz, barraRenderer, 2f));

        return luzGO;
    }



    List<GameObject> CrearLucesLED()
    {
        List<GameObject> luces = new List<GameObject>();

        luces.Add(CrearLuzLED(new Vector3(0, 3f, -4.8f), Color.cyan));
        luces.Add(CrearLuzLED(new Vector3(4.8f, 2.5f, 0), Color.magenta));
        luces.Add(CrearLuzLED(new Vector3(-4.8f, 2.5f, 0), Color.blue));

        luces.Add(CrearLuzLED(new Vector3(0, 2.5f, 2f), Color.white)); // luz frontal extra a la pizarra

        for (float x = -4f; x <= 4f; x += 2f)
            for (float z = -4f; z <= 4f; z += 2f)
                luces.Add(CrearLuzLED(new Vector3(x, 0.2f, z), Color.Lerp(Color.cyan, Color.magenta, Random.value)));

        for (float y = 0.6f; y <= 2.2f; y += 0.4f)
        {
            luces.Add(CrearLuzLED(new Vector3(-1.4f, y, -4.8f), Color.blue));
            luces.Add(CrearLuzLED(new Vector3(1.4f, y, -4.8f), Color.magenta));
        }

        for (float y = 1f; y <= 3f; y += 0.5f)
        {
            luces.Add(CrearLuzLED(new Vector3(-4.8f, y, -3f), Color.cyan));
            luces.Add(CrearLuzLED(new Vector3(4.8f, y, 3f), Color.magenta));
        }

        // Agregar solo si no existe ya una luz direccional
        if (FindObjectOfType<Light>() == null || !FindObjectOfType<Light>().type.Equals(LightType.Directional))
        {
            GameObject luzDireccional = new GameObject("LuzPrincipal");
            Light lightDir = luzDireccional.AddComponent<Light>();
            lightDir.type = LightType.Directional;
            lightDir.intensity = 1.5f;
            lightDir.color = Color.white;
            luzDireccional.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            luces.Add(luzDireccional);
        }

        return luces;
    }

    public void AgregarLucesLED(GameObject pizarra)
    {
        Vector3 izquierda = pizarra.transform.position + pizarra.transform.right * -1.5f;
        Vector3 derecha = pizarra.transform.position + pizarra.transform.right * 1.5f;

        CrearLuzLED(izquierda, pizarra.transform);
        CrearLuzLED(derecha, pizarra.transform);
    }
    void CrearLuzLED(Vector3 posicion, Transform parent)
    {
        GameObject luzGO = new GameObject("LuzLED");
        Light luz = luzGO.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = Color.cyan;
        luz.intensity = 3f;
        luz.range = 2f;
        luz.shadows = LightShadows.Soft;

        luzGO.transform.position = posicion;
        luzGO.transform.parent = parent;

        // Efecto visual: una barrita de color tipo LED
        GameObject barra = GameObject.CreatePrimitive(PrimitiveType.Cube);
        barra.transform.localScale = new Vector3(0.1f, 1.5f, 0.1f);
        barra.transform.position = posicion;
        barra.transform.parent = parent;
        barra.GetComponent<Renderer>().material.color = Color.cyan;
    }

    public GameObject CrearPizarraEnPared()
    {
        GameObject pizarra = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pizarra.name = "PizarraFlotante";
        pizarra.transform.localScale = new Vector3(4.5f, 3.5f, 0.05f);
        pizarra.transform.position = new Vector3(0, 2.2f, -0.05f);
        pizarra.transform.rotation = Quaternion.Euler(0, 0, 0);

        pizarra.GetComponent<Renderer>().material = CrearMaterial(Color.black);
        Destroy(pizarra.GetComponent<Collider>());

        return pizarra;
    }

    Material CrearMaterial(Color color)
    {
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.SetFloat("_Metallic", 0.4f);     // más metal
        mat.SetFloat("_Glossiness", 0.6f);   // más reflejo
        return mat;
    }
    public GameObject CrearPantallaHUD(string mensaje, Vector3 posicion)
    {
        // Crear un canvas flotante en World Space
        GameObject canvasGO = new GameObject("HUDCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        RectTransform rt = canvas.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(300, 150);  // tamaño del HUD
        canvasGO.transform.position = posicion;
        canvasGO.transform.rotation = Quaternion.Euler(0, 0, 0);

        // Fondo del HUD
        GameObject panelGO = new GameObject("Panel");
        panelGO.transform.parent = canvasGO.transform;
        RectTransform panelRT = panelGO.AddComponent<RectTransform>();
        panelRT.sizeDelta = new Vector2(300, 150);

        Image panelImage = panelGO.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.6f);  // semi-transparente negro

        // Texto flotante
        GameObject textoGO = new GameObject("TextoHUD");
        textoGO.transform.parent = panelGO.transform;
        RectTransform textoRT = textoGO.AddComponent<RectTransform>();
        textoRT.sizeDelta = new Vector2(280, 130);

        Text texto = textoGO.AddComponent<Text>();
        texto.text = mensaje;
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.alignment = TextAnchor.MiddleCenter;
        texto.fontSize = 32;
        texto.color = Color.cyan;
        texto.text = "Nivel 2 / 10";

        return canvasGO;
    }


}


