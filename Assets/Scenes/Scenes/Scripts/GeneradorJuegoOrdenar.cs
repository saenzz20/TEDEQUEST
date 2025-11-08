using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeneradorJuegoOrdenar : MonoBehaviour
{
    float ancho = 24f;
    float largo = 28f;
    float altura = 7f;


    void Start()
    {
        GenerarSalonCompleto();
        AgregarDecoraciones();
        CrearAreaDeJuegoExterna();
        CrearCanchaDeFutbol();
        CrearNino(new Vector3(-4, 0.5f, -4));
        CrearNino(new Vector3(-1, 0.5f, -4));
        AgregarNinoJuntoAlEscritorio();
        AgregarNinoEsperandoEnLaCancha();
        CrearMiniAula();

    }

    void GenerarSalonCompleto()
    {
        float ancho = 16f;
        float largo = 20f;
        float altura = 7f;
        float grosorPared = 0.2f;

        // Suelo
        GameObject suelo = GameObject.CreatePrimitive(PrimitiveType.Plane);
        suelo.transform.localScale = new Vector3(ancho / 10f, 1, largo / 10f);
        suelo.name = "Suelo";
        suelo.GetComponent<Renderer>().material.color = Color.gray;

        // Techo
        GameObject techo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        techo.transform.localScale = new Vector3(ancho, 0.1f, largo);
        techo.transform.position = new Vector3(0, altura, 0);
        techo.GetComponent<Renderer>().material.color = Color.white;

        // Pared posterior (cerrada)
        CrearPared(new Vector3(0, altura / 2, -largo / 2), new Vector3(ancho, altura, grosorPared), "Pared Posterior");

        // Pared frontal (cerrada, con pizarra)
        CrearPared(new Vector3(0, altura / 2, largo / 2), new Vector3(ancho, altura, grosorPared), "Pared Frontal");

        // Pared izquierda con ventanas
        CrearParedConVentanas(new Vector3(-ancho / 2, altura / 2, 0), new Vector3(grosorPared, altura, largo), 3, 2.5f);

        // Pared derecha con hueco de puerta
        CrearParedConPuerta(new Vector3(ancho / 2, altura / 2, 0), new Vector3(grosorPared, altura, largo), new Vector3(ancho / 2, 1.2f, -largo / 2 + 2f));

        // Pizarra
        GameObject pizarra = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pizarra.transform.localScale = new Vector3(7f, 2f, 0.1f);
        pizarra.transform.position = new Vector3(0, 1.6f, largo / 2 - 0.15f);
        pizarra.GetComponent<Renderer>().material.color = new Color(0.1f, 0.3f, 0.1f);

        // Escritorio docente
        GameObject escritorio = GameObject.CreatePrimitive(PrimitiveType.Cube);
        escritorio.transform.localScale = new Vector3(2.5f, 1f, 1.2f);
        escritorio.transform.position = new Vector3(0, 0.5f, largo / 2 - 1.5f);
        escritorio.GetComponent<Renderer>().material.color = new Color(0.6f, 0.4f, 0.2f);

        // Luz
        GameObject luz = new GameObject("Luz Direccional");
        Light luzComp = luz.AddComponent<Light>();
        luzComp.type = LightType.Directional;
        luzComp.intensity = 1.2f;
        luz.transform.rotation = Quaternion.Euler(50, -30, 0);
        RenderSettings.ambientLight = new Color(0.75f, 0.75f, 0.75f);

        // Carpetas
        GenerarCarpetas(3, 3, new Vector3(-6.5f, 0, -4f));

        // Librero
        GameObject librero = GameObject.CreatePrimitive(PrimitiveType.Cube);
        librero.transform.localScale = new Vector3(1.2f, 2.5f, 0.4f);
        librero.transform.position = new Vector3(-ancho / 2 + 1f, 1.25f, largo / 2 - 2f);
        librero.GetComponent<Renderer>().material.color = new Color(0.4f, 0.3f, 0.2f);

        // Planta
        GameObject maceta = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        maceta.transform.localScale = new Vector3(0.5f, 0.4f, 0.5f);
        maceta.transform.position = new Vector3(ancho / 2 - 1f, 0.2f, largo / 2 - 2f);
        maceta.GetComponent<Renderer>().material.color = new Color(0.4f, 0.2f, 0.1f);

        GameObject hoja = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        hoja.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
        hoja.transform.position = maceta.transform.position + new Vector3(0, 0.8f, 0);
        hoja.GetComponent<Renderer>().material.color = Color.green;

        // Pasillo exterior
        GameObject pasillo = GameObject.CreatePrimitive(PrimitiveType.Plane);
        pasillo.transform.localScale = new Vector3(2, 1, 4);
        pasillo.transform.position = new Vector3(ancho, 0, -largo / 2 + 2f);
        pasillo.GetComponent<Renderer>().material.color = new Color(0.7f, 0.7f, 0.75f);
    }

    void CrearPared(Vector3 posicion, Vector3 escala, string nombre)
    {
        GameObject pared = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pared.transform.position = posicion;
        pared.transform.localScale = escala;
        pared.name = nombre;
        pared.GetComponent<Renderer>().material.color = Color.white;
    }

    void CrearParedConVentanas(Vector3 posicion, Vector3 escala, int cantidad, float alturaCentro)
    {
        GameObject pared = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pared.transform.position = posicion;
        pared.transform.localScale = escala;
        pared.GetComponent<Renderer>().material.color = Color.white;

        float espacio = escala.z / (cantidad + 1);
        for (int i = 1; i <= cantidad; i++)
        {
            GameObject ventana = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ventana.transform.localScale = new Vector3(0.05f, 1.2f, 1.5f);
            ventana.transform.position = posicion + new Vector3(0, alturaCentro, -escala.z / 2 + i * espacio);
            ventana.GetComponent<Renderer>().material.color = new Color(0.6f, 0.8f, 1f, 0.3f);
        }
    }

    void CrearParedConPuerta(Vector3 posicion, Vector3 escala, Vector3 puertaPos)
    {
        // Pared dividida en 2 secciones (arriba y abajo) dejando hueco
        float puertaAltura = 2.4f;
        float espacioSuperior = altura - puertaAltura;
        float mitadZ = escala.z / 2;

        // Sección superior
        GameObject paredArriba = GameObject.CreatePrimitive(PrimitiveType.Cube);
        paredArriba.transform.localScale = new Vector3(escala.x, espacioSuperior, escala.z);
        paredArriba.transform.position = new Vector3(posicion.x, posicion.y + puertaAltura / 2, posicion.z);
        paredArriba.GetComponent<Renderer>().material.color = Color.white;

        // Sección inferior con hueco
        GameObject paredIzq = GameObject.CreatePrimitive(PrimitiveType.Cube);
        paredIzq.transform.localScale = new Vector3(escala.x, puertaAltura, mitadZ - 1.5f);
        paredIzq.transform.position = new Vector3(posicion.x, puertaPos.y, posicion.z - 2.5f);
        paredIzq.GetComponent<Renderer>().material.color = Color.white;

        GameObject paredDer = GameObject.CreatePrimitive(PrimitiveType.Cube);
        paredDer.transform.localScale = new Vector3(escala.x, puertaAltura, mitadZ - 1.5f);
        paredDer.transform.position = new Vector3(posicion.x, puertaPos.y, posicion.z + 2.7f);
        paredDer.GetComponent<Renderer>().material.color = Color.white;

        // Simulación de puerta (marco)
        GameObject marco = GameObject.CreatePrimitive(PrimitiveType.Cube);
        marco.transform.localScale = new Vector3(1.2f, 2.4f, 0.05f);
        marco.transform.position = new Vector3(ancho / 2, 1.2f, -largo / 2 + 2f);
        marco.GetComponent<Renderer>().material.color = new Color(0.5f, 0.25f, 0.1f);
        marco.AddComponent<BoxCollider>().isTrigger = true;
        var intPuerta = marco.AddComponent<ObjetoInteractivo>();
        intPuerta.mensaje = "Has tocado la puerta. ¿Quieres salir?";
    }

    void GenerarCarpetas(int filas, int columnas, Vector3 origen)
    {
        float espacioX = 4.5f;
        float espacioZ = 4.5f;

        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                Vector3 posMesa = origen + new Vector3(j * espacioX, 0.5f, i * espacioZ);
                GameObject mesa = GameObject.CreatePrimitive(PrimitiveType.Cube);
                mesa.transform.position = posMesa;
                mesa.transform.localScale = new Vector3(1.6f, 0.8f, 1.2f);
                mesa.GetComponent<Renderer>().material.color = new Color(0.7f, 0.5f, 0.3f);

                Vector3 posSilla = posMesa + new Vector3(0, -0.4f, -1f);
                GameObject silla = GameObject.CreatePrimitive(PrimitiveType.Cube);
                silla.transform.position = posSilla;
                silla.transform.localScale = new Vector3(1.2f, 0.6f, 1f);
                silla.GetComponent<Renderer>().material.color = new Color(0.5f, 0.4f, 0.2f);
            }
        }
    }
    void AgregarDecoraciones()
    {
        // ?? Reloj de pared
        GameObject baseReloj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        baseReloj.transform.localScale = new Vector3(1f, 0.05f, 1f);
        baseReloj.transform.position = new Vector3(-6f, 3.5f, 9.9f);
        baseReloj.GetComponent<Renderer>().material.color = Color.white;
        baseReloj.AddComponent<BoxCollider>().isTrigger = true;
        var intReloj = baseReloj.AddComponent<ObjetoInteractivo>();
        intReloj.mensaje = "¡Tocaste el reloj de la pared!";

        GameObject agujaHora = GameObject.CreatePrimitive(PrimitiveType.Cube);
        agujaHora.transform.localScale = new Vector3(0.1f, 0.6f, 0.1f);
        agujaHora.transform.position = baseReloj.transform.position + new Vector3(0, 0.3f, 0);
        agujaHora.GetComponent<Renderer>().material.color = Color.black;
        agujaHora.transform.parent = baseReloj.transform;

        GameObject agujaMinuto = GameObject.CreatePrimitive(PrimitiveType.Cube);
        agujaMinuto.transform.localScale = new Vector3(0.05f, 0.9f, 0.05f);
        agujaMinuto.transform.position = baseReloj.transform.position + new Vector3(0, 0.45f, 0);
        agujaMinuto.GetComponent<Renderer>().material.color = Color.gray;
        agujaMinuto.transform.parent = baseReloj.transform;

        // ??? Cuadros decorativos
        for (int i = 0; i < 3; i++)
        {
            GameObject cuadro = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cuadro.transform.localScale = new Vector3(1.5f, 1f, 0.1f);
            cuadro.transform.position = new Vector3(-6f + i * 3f, 2.5f, -9.9f);
            cuadro.GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value);
            cuadro.AddComponent<BoxCollider>().isTrigger = true;
            var intCuadro = cuadro.AddComponent<ObjetoInteractivo>();
            intCuadro.mensaje = "¡Qué bonito cuadro tocaste!";
        }

        // ?? Panel con letras coloridas
        string letras = "A B C D E";
        for (int i = 0; i < letras.Length; i += 2)
        {
            GameObject letra = GameObject.CreatePrimitive(PrimitiveType.Cube);
            letra.transform.localScale = new Vector3(0.5f, 0.5f, 0.05f);
            letra.transform.position = new Vector3(-3f + i * 0.6f, 1.5f, -9.9f);
            letra.GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value);
        }

        // ?? Zona de arte
        for (int i = 0; i < 3; i++)
        {
            GameObject pincel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pincel.transform.localScale = new Vector3(0.1f, 0.5f, 0.1f);
            pincel.transform.position = new Vector3(6 + i * 0.5f, 0.25f, -7f);
            pincel.GetComponent<Renderer>().material.color = Color.red;
            pincel.AddComponent<BoxCollider>().isTrigger = true;
            var intPincel = pincel.AddComponent<ObjetoInteractivo>();
            intPincel.mensaje = "¡Este pincel está listo para pintar!";
        }

        GameObject cuboPintura = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cuboPintura.transform.localScale = new Vector3(1f, 0.5f, 1f);
        cuboPintura.transform.position = new Vector3(7f, 0.25f, -7.5f);
        cuboPintura.GetComponent<Renderer>().material.color = Color.cyan;

        // ?? Botellas en carpetas
        for (int i = 0; i < 3; i++)
        {
            GameObject botella = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            botella.transform.localScale = new Vector3(0.2f, 0.6f, 0.2f);
            botella.transform.position = new Vector3(-4.5f + i * 3f, 0.9f, -4f);
            botella.GetComponent<Renderer>().material.color = Color.blue;
            botella.AddComponent<BoxCollider>().isTrigger = true;
            var intBotella = botella.AddComponent<ObjetoInteractivo>();
            intBotella.mensaje = "¡Tocaste la botella!";
        }

        // ?? Caja de materiales
        GameObject caja = GameObject.CreatePrimitive(PrimitiveType.Cube);
        caja.transform.localScale = new Vector3(1.5f, 0.6f, 1.5f);
        caja.transform.position = new Vector3(-6f, 0.3f, 6f);
        caja.GetComponent<Renderer>().material.color = new Color(0.5f, 0.3f, 0.2f);

        // ?? Altavoz decorativo
        GameObject altavoz = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        altavoz.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        altavoz.transform.position = new Vector3(6f, 4.5f, -9f);
        altavoz.GetComponent<Renderer>().material.color = Color.black;
    }
    void CrearAreaDeJuegoExterna()
    {
        // 🟩 Piso de césped
        GameObject cesped = GameObject.CreatePrimitive(PrimitiveType.Plane);
        cesped.transform.localScale = new Vector3(3, 1, 3); // más grande
        cesped.transform.position = new Vector3(20f, 0, 0); // a un costado del aula
        cesped.GetComponent<Renderer>().material.color = new Color(0.3f, 0.8f, 0.3f); // verde césped

        // 🟦 Área delimitada (líneas blancas tipo cancha)
        GameObject limite = GameObject.CreatePrimitive(PrimitiveType.Cube);
        limite.transform.localScale = new Vector3(18f, 0.1f, 0.2f);
        limite.transform.position = new Vector3(20f, 0.05f, -7f);
        limite.GetComponent<Renderer>().material.color = Color.white;

        GameObject limite2 = Instantiate(limite);
        limite2.transform.position = new Vector3(20f, 0.05f, 7f);

        GameObject limiteLado1 = Instantiate(limite);
        limiteLado1.transform.localScale = new Vector3(0.2f, 0.1f, 14f);
        limiteLado1.transform.position = new Vector3(11f, 0.05f, 0);

        GameObject limiteLado2 = Instantiate(limiteLado1);
        limiteLado2.transform.position = new Vector3(29f, 0.05f, 0);

        // 🟢 Pelotas
        for (int i = 0; i < 3; i++)
        {
            GameObject pelota = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pelota.transform.localScale = Vector3.one * 1.5f;
            pelota.transform.position = new Vector3(18 + i * 2f, 1f, 0);
            pelota.GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value);
            pelota.AddComponent<Rigidbody>(); // Para que se muevan con colisión
        }

        // 🪑 Banca
        GameObject banca = GameObject.CreatePrimitive(PrimitiveType.Cube);
        banca.transform.localScale = new Vector3(3f, 0.3f, 1f);
        banca.transform.position = new Vector3(21f, 0.15f, 8.5f);
        banca.GetComponent<Renderer>().material.color = new Color(0.5f, 0.3f, 0.1f);

        GameObject respaldo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        respaldo.transform.localScale = new Vector3(3f, 1f, 0.2f);
        respaldo.transform.position = new Vector3(21f, 0.8f, 8.9f);
        respaldo.GetComponent<Renderer>().material.color = new Color(0.4f, 0.2f, 0.1f);

        // 🪧 Cartel motivacional
        GameObject cartel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cartel.transform.localScale = new Vector3(4f, 2f, 0.1f);
        cartel.transform.position = new Vector3(20f, 2f, -10f);
        cartel.GetComponent<Renderer>().material.color = Color.yellow;

        // Texto simulado con cubos
        for (int i = 0; i < 5; i++)
        {
            GameObject letra = GameObject.CreatePrimitive(PrimitiveType.Cube);
            letra.transform.localScale = new Vector3(0.4f, 0.4f, 0.1f);
            letra.transform.position = new Vector3(18f + i * 0.9f, 2f, -9.9f);
            letra.GetComponent<Renderer>().material.color = Color.red;
        }

        // 🔙 Flecha/camino para volver al aula
        for (int i = 0; i < 5; i++)
        {
            GameObject flecha = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            flecha.transform.localScale = new Vector3(0.3f, 0.05f, 0.3f);
            flecha.transform.position = new Vector3(20 - i * 2, 0.05f, 0);
            flecha.GetComponent<Renderer>().material.color = Color.white;
        }

        // Suelo plano de color único
        GameObject sueloPatio = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sueloPatio.transform.localScale = new Vector3(60f, 0.1f, 60f); // mucho más grande
        sueloPatio.transform.position = new Vector3(20f, -0.05f, 0f);  // ligeramente hundido
        sueloPatio.GetComponent<Renderer>().material.color = new Color(0.2f, 0.7f, 0.2f); // verde claro


    }

    void CrearCanchaDeFutbol()
    {
        // 1. 🟩 Piso verde para el campo
        GameObject campo = GameObject.CreatePrimitive(PrimitiveType.Plane);
        campo.transform.localScale = new Vector3(4, 1, 6); // más grande
        campo.transform.position = new Vector3(40f, 0f, 0f);
        campo.GetComponent<Renderer>().material.color = new Color(0.2f, 0.7f, 0.2f); // verde césped

        // 2. ⚽ Líneas blancas delimitando la cancha
        float anchoCancha = 16f;
        float largoCancha = 30f;

        GameObject lineaLateral1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lineaLateral1.transform.localScale = new Vector3(anchoCancha, 0.1f, 0.2f);
        lineaLateral1.transform.position = new Vector3(40f, 0.05f, -largoCancha / 2);
        lineaLateral1.GetComponent<Renderer>().material.color = Color.white;

        GameObject lineaLateral2 = Instantiate(lineaLateral1);
        lineaLateral2.transform.position = new Vector3(40f, 0.05f, largoCancha / 2);

        GameObject lineaFondo1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lineaFondo1.transform.localScale = new Vector3(0.2f, 0.1f, largoCancha);
        lineaFondo1.transform.position = new Vector3(40f - anchoCancha / 2, 0.05f, 0f);
        lineaFondo1.GetComponent<Renderer>().material.color = Color.white;

        GameObject lineaFondo2 = Instantiate(lineaFondo1);
        lineaFondo2.transform.position = new Vector3(40f + anchoCancha / 2, 0.05f, 0f);

        // 3. 🥅 Arcos de fútbol
        CrearArco(new Vector3(40f - anchoCancha / 2 + 1f, 0f, 0f), true);
        CrearArco(new Vector3(40f + anchoCancha / 2 - 1f, 0f, 0f), false);

        // 4. ⚽ Pelota jugable
        GameObject pelota = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        pelota.transform.localScale = Vector3.one * 1.2f;
        pelota.transform.position = new Vector3(40f, 1f, 0f);
        pelota.GetComponent<Renderer>().material.color = Color.red;
        pelota.AddComponent<Rigidbody>().mass = 0.5f;
        // Agregar Rigidbody para que pueda moverse
        //Rigidbody rb = pelota.AddComponent<Rigidbody>();
        //rb.mass = 0.5f;
        //rb.drag = 0.2f;
        //rb.angularDrag = 0.05f;
        //rb.useGravity = true;

    }

    void CrearArco(Vector3 posicion, bool esIzquierdo)
    {
        float alturaPoste = 2f;
        float anchoArco = 4.2f;

        // Postes laterales
        GameObject posteIzq = GameObject.CreatePrimitive(PrimitiveType.Cube);
        posteIzq.transform.localScale = new Vector3(0.2f, alturaPoste, 0.2f);
        posteIzq.transform.position = posicion + new Vector3(0f, alturaPoste / 2f, -2f); // ¡Apoyado en el suelo!
        posteIzq.GetComponent<Renderer>().material.color = Color.gray;

        GameObject posteDer = Instantiate(posteIzq);
        posteDer.transform.position = posicion + new Vector3(0f, alturaPoste / 2f, 2f);

        // Barra superior
        GameObject barra = GameObject.CreatePrimitive(PrimitiveType.Cube);
        barra.transform.localScale = new Vector3(0.2f, 0.2f, anchoArco);
        barra.transform.position = posicion + new Vector3(0f, alturaPoste, 0f); // Justo encima de los postes
        barra.GetComponent<Renderer>().material.color = Color.gray;
    }

    void CrearNino(Vector3 posicion)
    {
        GameObject cuerpo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        cuerpo.transform.localScale = new Vector3(0.5f, 1f, 0.5f);
        cuerpo.transform.position = posicion;
        cuerpo.GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value);

        GameObject cabeza = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        cabeza.transform.localScale = Vector3.one * 0.5f;
        cabeza.transform.position = posicion + new Vector3(0f, 1.3f, 0f);
        cabeza.GetComponent<Renderer>().material.color = Color.yellow;
    }

    void AgregarNinoJuntoAlEscritorio()
    {
        GameObject modeloOriginal = Resources.Load<GameObject>("XBotSalute");

        if (modeloOriginal != null)
        {
            Vector3 posicion = new Vector3(-6.5f, 0f, -6.5f);
            GameObject nino = Instantiate(modeloOriginal, posicion, Quaternion.Euler(0, 90, 0));
            nino.transform.localScale = Vector3.one;

            // Asignar Animator Controller por código
            Animator animator = nino.GetComponent<Animator>();
            RuntimeAnimatorController controller = Resources.Load<RuntimeAnimatorController>("XBotController");
            if (animator != null && controller != null)
            {
                animator.runtimeAnimatorController = controller;
            }

            Debug.Log("Niño colocado y animado al lado del escritorio.");
        }
        else
        {
            Debug.LogError("No se encontró el modelo 'XBotSalute' en Resources.");
        }
    }
    void AgregarNinoEsperandoEnLaCancha()
    {
        GameObject modeloOriginal = Resources.Load<GameObject>("XBotFlip");

        if (modeloOriginal != null)
        {
            // Elevamos más alto por seguridad (1.0f) y luego ajustamos manualmente si es necesario
            Vector3 posicion = new Vector3(48f, 0.1f, 2f);
            GameObject nino = Instantiate(modeloOriginal, posicion, Quaternion.Euler(0, -90, 0));
            nino.transform.localScale = Vector3.one;

            // Desactiva física si la tiene
            Rigidbody rb = nino.GetComponent<Rigidbody>();
            if (rb != null) Destroy(rb);

            // Colisionador para evitar que flote o atraviese el suelo
            if (nino.GetComponent<Collider>() == null)
            {
                CapsuleCollider col = nino.AddComponent<CapsuleCollider>();
                col.center = new Vector3(0f, 1f, 0f); // centro del cuerpo
                col.height = 2f;
                col.radius = 0.3f;
            }

            // Animación
            Animator animator = nino.GetComponent<Animator>();
            RuntimeAnimatorController controller = Resources.Load<RuntimeAnimatorController>("XBotIdleController");

            if (animator != null && controller != null)
                animator.runtimeAnimatorController = controller;

            Debug.Log("Niño agregado en la cancha sin hundirse.");
        }
        else
        {
            Debug.LogError("No se encontró 'XBotFlip' en Resources.");
        }
    }
////////////////////////////////////////////////////////////////////////////////////////////////
    void CrearMiniAula()
    {   
        float ancho = 12f;
        float largo = 14f;
        float altura = 5f;
        float grosor = 0.2f;
        Vector3 centro = new Vector3(25f, 0, 15f);

        Color colorLadrillo = new Color(0.7f, 0.3f, 0.2f); // rojo ladrillo

        // Suelo
        GameObject suelo = GameObject.CreatePrimitive(PrimitiveType.Plane);
        suelo.transform.localScale = new Vector3(ancho / 10f, 1, largo / 10f);
        suelo.transform.position = centro;
        suelo.name = "SueloMiniAula";
        suelo.GetComponent<Renderer>().material.color = new Color(0.95f, 0.95f, 0.95f);

        // Techo
        GameObject techo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        techo.transform.localScale = new Vector3(ancho, 0.1f, largo);
        techo.transform.position = centro + new Vector3(0, altura, 0);
        techo.GetComponent<Renderer>().material.color = Color.white;

        // Pared frontal (cerrada completamente)
        CrearPared(centro + new Vector3(0, altura / 2f, largo / 2f), new Vector3(ancho, altura, grosor), "ParedMini_Front", colorLadrillo);

        // Pared izquierda
        CrearPared(centro + new Vector3(-ancho / 2f, altura / 2f, 0), new Vector3(grosor, altura, largo), "ParedMini_Izq", colorLadrillo);

        // Pared derecha
        CrearPared(centro + new Vector3(ancho / 2f, altura / 2f, 0), new Vector3(grosor, altura, largo), "ParedMini_Der", colorLadrillo);

        // Entrada en la pared posterior (abertura tipo puerta centrada)
        float aberturaAncho = 4f;
        float aberturaAlto = 2.2f;
        float resto = (ancho - aberturaAncho) / 2f;
        float restoAltura = altura - aberturaAlto;

        // Lado izquierdo de la pared posterior
        CrearPared(centro + new Vector3(-aberturaAncho / 2f - resto / 2f, altura / 2f, -largo / 2f), new Vector3(resto, altura, grosor), "ParedMini_BackIzq", colorLadrillo);

        // Lado derecho de la pared posterior
        CrearPared(centro + new Vector3(aberturaAncho / 2f + resto / 2f, altura / 2f, -largo / 2f), new Vector3(resto, altura, grosor), "ParedMini_BackDer", colorLadrillo);

        // Parte superior (encima de la puerta)
        CrearPared(centro + new Vector3(0, aberturaAlto + restoAltura / 2f, -largo / 2f), new Vector3(aberturaAncho, restoAltura, grosor), "ParedMini_BackArriba", colorLadrillo);

        // Luz interior
        GameObject luz = new GameObject("LuzMiniAula");
        Light lightComp = luz.AddComponent<Light>();
        lightComp.type = LightType.Point;
        lightComp.range = 15f;
        lightComp.intensity = 1.1f;
        luz.transform.position = centro + new Vector3(0, altura - 0.5f, 0);

        // 🧸 Oso dentro de la mini aula
        // 🧸 Oso dentro de la mini aula
        GameObject oso = Resources.Load<GameObject>("Juguetes/OsoCafe"); // Reemplaza con el nombre exacto del archivo
        if (oso != null)
        {
            Vector3 posicionOso = centro + new Vector3(-2f, 0f, -2f); // dentro del aula
            GameObject osoInstancia = Instantiate(oso, posicionOso, Quaternion.identity);
            osoInstancia.transform.localScale = Vector3.one * 0.4f; // tamaño reducido
        }
        else
        {
            Debug.LogError("No se encontró el oso en Resources/Juguetes/OsoCafe");
        }

        // 🚗 Carrito dentro de la mini aula

        // 🚗 Carrito dentro de la mini aula
        GameObject carrito = Resources.Load<GameObject>("Juguetes/carrito"); // nombre exacto
        Material matCarrito = Resources.Load<Material>("Juguetes/MaterialCarrito");
        AudioClip sonidoCarrito = Resources.Load<AudioClip>("Sonidos/sonidoCarrito"); // sonido en Resources/Sonidos

        if (carrito != null)
        {
            Vector3 posicionCarrito = centro + new Vector3(-3f, 0f, -2f);
            GameObject carritoInstancia = Instantiate(carrito, posicionCarrito, Quaternion.identity);
            carritoInstancia.transform.localScale = Vector3.one * 0.9f;

            // Colisionador Trigger para detectar cercanía
            BoxCollider trigger = carritoInstancia.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.5f, 0f);
            trigger.size = new Vector3(2f, 1f, 2f);

            // Agregar script interactivo
            var interactivo = carritoInstancia.AddComponent<JugueteInteractivo>();
            interactivo.mensaje = "¡Es un auto veloz!";
            interactivo.sonido = sonidoCarrito;

            // Aplicar material al modelo
            if (matCarrito != null)
            {
                Renderer[] renderers = carritoInstancia.GetComponentsInChildren<Renderer>();
                foreach (Renderer r in renderers)
                {
                    r.material = matCarrito;
                }
            }
            else
            {
                Debug.LogWarning("No se encontró el material 'MaterialCarrito'");
            }
        }
        else
        {
            Debug.LogError("No se encontró el modelo 'carrito' en Resources/Juguetes");
        }


        GameObject motito = Resources.Load<GameObject>("Juguetes/motito");
        Material matMotito = Resources.Load<Material>("Juguetes/MaterialMotito");
        AudioClip sonidoMotito = Resources.Load<AudioClip>("Sonidos/sonidoMotito"); // asegúrate que esté en Resources/Sonidos

        if (motito != null)
        {
            Vector3 posicionMotito = centro + new Vector3(-4f, 0f, -4f);
            GameObject motitoInstancia = Instantiate(motito, posicionMotito, Quaternion.identity);
            motitoInstancia.transform.localScale = Vector3.one * 0.9f; // tamaño proporcional corregido

            // Colisionador Trigger para detectar cercanía
            BoxCollider trigger = motitoInstancia.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.5f, 0f);
            trigger.size = new Vector3(2f, 1f, 2f);

            // Agregar script interactivo
            var interactivo = motitoInstancia.AddComponent<JugueteInteractivo>();
            interactivo.mensaje = "¡Es una moto divertida!";
            interactivo.sonido = sonidoMotito;

            // Aplicar material
            if (matMotito != null)
            {
                Renderer[] renderers = motitoInstancia.GetComponentsInChildren<Renderer>();
                foreach (Renderer r in renderers)
                {
                    r.material = matMotito;
                }
            }
            else
            {
                Debug.LogWarning("No se encontró el material 'MaterialMotito'");
            }
        }
        else
        {
            Debug.LogError("No se encontró el modelo 'motito' en Resources/Juguetes");
        }




        // 🚗 ositos dentro de la mini aula
        GameObject ositos = Resources.Load<GameObject>("Juguetes/ositos");
        Material matOsitos = Resources.Load<Material>("Juguetes/MaterialOsitos");
        AudioClip sonidoOsitos = Resources.Load<AudioClip>("Sonidos/sonidoOsitos"); // debe estar en Resources/Sonidos

        if (ositos != null)
        {
            Vector3 posicionOsitos = centro + new Vector3(-5f, 0f, -1f);
            GameObject ositosInstancia = Instantiate(ositos, posicionOsitos, Quaternion.identity);
            ositosInstancia.transform.localScale = Vector3.one * 0.9f;

            // Colisionador Trigger para interacción
            BoxCollider trigger = ositosInstancia.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.5f, 0f);
            trigger.size = new Vector3(2f, 1f, 2f);

            // Agregar script interactivo
            var interactivo = ositosInstancia.AddComponent<JugueteInteractivo>();
            interactivo.mensaje = "¡Es un osito adorable!";
            interactivo.sonido = sonidoOsitos;

            // Asignar material
            if (matOsitos != null)
            {
                Renderer[] renderers = ositosInstancia.GetComponentsInChildren<Renderer>();
                foreach (Renderer r in renderers)
                {
                    r.material = matOsitos;
                }
            }
            else
            {
                Debug.LogWarning("No se encontró el material 'MaterialOsitos'");
            }
        }
        else
        {
            Debug.LogError("No se encontró el modelo 'ositos' en Resources/Juguetes");
        }
    

    // Método reutilizable para crear paredes
    void CrearPared(Vector3 posicion, Vector3 escala, string nombre, Color color)
    {
        GameObject pared = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pared.transform.position = posicion;
        pared.transform.localScale = escala;
        pared.name = nombre;
        pared.GetComponent<Renderer>().material.color = color;
    }

    }

}