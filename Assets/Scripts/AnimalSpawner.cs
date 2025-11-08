using System.Collections.Generic;
using UnityEngine;


public class AnimalSpawner : MonoBehaviour
{
    [Header("Prefabs (asigna tus prefabs de animales desde Assets)")]
    public List<GameObject> animalPrefabs; // prefabs deben contener Collider y Animator opcional


    [Header("Spawn area (define centro y tamaño)")]
    public Transform spawnCenter; // puedes crear un empty como referencia
    public Vector3 spawnAreaSize = new Vector3(10f, 0f, 8f);


    [Header("Runtime")]
    public List<GameObject> spawned = new List<GameObject>();


    // Spawn para un trial
    public void SpawnForTrial(int totalToSpawn, string targetSpecies, int targetCount, float movingProbability, bool selectMovingOnly)
    {
        if (animalPrefabs == null || animalPrefabs.Count == 0)
        {
            Debug.LogError("No hay prefabs asignados en AnimalSpawner");
            return;
        }


        // Elegimos índice de target prefabs según nombre de especie
        // Si targetSpecies == "ANY" -> elegimos aleatorio


        // Primero crear una copia mutable de prefabs para escoger
        for (int i = 0; i < totalToSpawn; i++)
        {
            Vector3 pos = GetRandomPointInArea();
            GameObject prefab = animalPrefabs[Random.Range(0, animalPrefabs.Count)];


            GameObject go = Instantiate(prefab, pos, Quaternion.Euler(0, Random.Range(0, 360), 0));
            spawned.Add(go);


            // Preparar AnimalController
            AnimalController ac = go.GetComponent<AnimalController>();
            if (ac == null) ac = go.AddComponent<AnimalController>(); // añade si no existe


            // Determinar si es target
            bool isTarget = false;
            if (ac.speciesName == targetSpecies) isTarget = true;
            // si targetSpecies == "ANY" aleatorizamos targets por cantidad


            // En caso de que no haya coincidencias de nombre, también permitimos que haya targets aleatorios
            // (si targetCount > 0)


            // Simple: asignamos isTarget aleatoriamente si speciesName no coincide y aún quedan targets por asignar
            // Recuento de targets asignados
        }


        // Asignación final de targets: para facilidad, elegimos N random entre spawned y marcamos como target según targetCount.
        int assigned = 0;
        List<GameObject> shuffled = new List<GameObject>(spawned);
        for (int s = 0; s < 10; s++) ShuffleList(shuffled); // mezcla


        for (int j = 0; j < shuffled.Count && assigned < targetCount; j++)
        {
            AnimalController ac = shuffled[j].GetComponent<AnimalController>();
            if (ac == null) continue;
            ac.isTarget = true;
            assigned++;
        }

        foreach (var g in spawned)
        {
            AnimalController ac = g.GetComponent<AnimalController>();
            if (ac == null) continue;


            bool moving = Random.value < movingProbability;
            if (selectMovingOnly && !ac.isTarget)
            {
                // Si la instrucción pide seleccionar SOLO los que se mueven, hacemos que algunos targets sean moving
                moving = ac.isTarget ? true : moving;
            }


            float speed = moving ? Random.Range(0.6f, 1.6f) : 0f;
            ac.Initialize(ac.speciesName, ac.isTarget, moving, speed);
        }
    }


    public void ClearSpawned()
    {
        foreach (var g in spawned) if (g != null) Destroy(g);
        spawned.Clear();
    }


    public void DisableAll()
    {
        foreach (var g in spawned)
        {
            if (g == null) continue;
            var ac = g.GetComponent<AnimalController>();
            if (ac != null) ac.DisableInteraction();
        }
    }


    Vector3 GetRandomPointInArea()
    {
        Vector3 half = spawnAreaSize * 0.5f;
        float x = Random.Range(-half.x, half.x);
        float y = 0f; // mantener en suelo
        float z = Random.Range(-half.z, half.z);
        Vector3 local = new Vector3(x, y, z);
        return (spawnCenter != null) ? spawnCenter.position + local : transform.position + local;
    }


    void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int r = Random.Range(i, list.Count);
            T tmp = list[i];
            list[i] = list[r];
            list[r] = tmp;
        }
    }
}