using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("References")]
    public AnimalSpawner spawner;
    public AttentionUIManager uiManager;
    public InstructionManager instructionManager;
    public DataLogger dataLogger;

    [Header("Session settings")]
    public int trialsPerSession = 8;
    public float trialDuration = 12f; // segundos por trial
    public int spawnCount = 8; // total objetos por trial
    public int targetCount = 2; // cuantos objetivos en cada trial
    [Range(0f, 1f)] public float movingProbability = 0.4f;

    [HideInInspector] public float trialStartTime;

    private int currentTrial = 0;
    private bool trialRunning = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // validar referencias
        if (spawner == null || uiManager == null || instructionManager == null || dataLogger == null)
        {
            Debug.LogError("Asigna todas las referencias en GameManager: spawner, uiManager, instructionManager, dataLogger");
            return;
        }

        StartCoroutine(RunSession());
    }

    private IEnumerator RunSession()
    {
        yield return new WaitForSeconds(0.5f);

        for (currentTrial = 1; currentTrial <= trialsPerSession; currentTrial++)
        {
            // preparar trial
            var instr = instructionManager.GetNextInstruction();
            uiManager.ShowInstruction(instr.instructionText);  // ✅ corregido

            spawner.ClearSpawned();

            spawner.SpawnForTrial(spawnCount, instr.targetSpecies, targetCount, movingProbability, instr.selectMovingOnly);

            // iniciar trial
            trialStartTime = Time.time;
            trialRunning = true;

            dataLogger.StartTrial(currentTrial, instr.instructionText, spawnCount, targetCount);

            float t = 0f;
            while (t < trialDuration)
            {
                t += Time.deltaTime;
                uiManager.UpdateTimer(trialDuration - t);  // ✅ corregido
                yield return null;
            }

            // finalizar trial
            trialRunning = false;
            spawner.DisableAll(); // evitan más seleccion
            uiManager.ShowMessage("Fin del intento");

            dataLogger.EndTrial(trialDuration);
            dataLogger.CommitTrial();

            yield return new WaitForSeconds(1f);
            uiManager.HideMessage();
        }

        // sesión completa
        uiManager.ShowMessage("Sesión completada. Guardando datos...");
        dataLogger.SaveAllToFile();
        yield return new WaitForSeconds(1f);
        uiManager.ShowMessage("Datos guardados en: " + DataLogger.GetSavePath());
    }

    // Llamado por AnimalController cuando el usuario selecciona un animal
    public void ReportSelection(AnimalController animal, float timeSinceTrialStart)
    {
        if (!trialRunning) return;

        bool correct = animal.isTarget;

        dataLogger.LogSelection(animal.speciesName, correct, timeSinceTrialStart);
        uiManager.PlaySelectionFeedback(correct);
    }
}
