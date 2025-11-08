using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;


[Serializable]
public class SelectionEvent
{
    public string species;
    public bool correct;
    public float timeSinceTrialStart;
}


[Serializable]
public class TrialData
{
    public int trialNumber;
    public string instruction;
    public int spawnedCount;
    public int targetCount;
    public float trialDuration;


    public List<SelectionEvent> selections = new List<SelectionEvent>();
}


[Serializable]
public class SessionData
{
    public List<TrialData> trials = new List<TrialData>();
}


public class DataLogger : MonoBehaviour
{
    private SessionData session = new SessionData();
    private TrialData currentTrialData;


    public void StartTrial(int trialNumber, string instruction, int spawnedCount, int targetCount)
    {
        currentTrialData = new TrialData();
        currentTrialData.trialNumber = trialNumber;
        currentTrialData.instruction = instruction;
        currentTrialData.spawnedCount = spawnedCount;
        currentTrialData.targetCount = targetCount;
        currentTrialData.trialDuration = 0f;
    }


    public void LogSelection(string species, bool correct, float timeSinceTrialStart)
    {
        if (currentTrialData == null) return;
        SelectionEvent ev = new SelectionEvent { species = species, correct = correct, timeSinceTrialStart = timeSinceTrialStart };
        currentTrialData.selections.Add(ev);
    }


    public void EndTrial(float duration)
    {
        if (currentTrialData == null) return;
        currentTrialData.trialDuration = duration;
    }


    public void CommitTrial()
    {
        if (currentTrialData == null) return;
        session.trials.Add(currentTrialData);
        currentTrialData = null;
    }


    public void SaveAllToFile()
    {
        string json = JsonUtility.ToJson(session, true);
        string path = GetSavePath();
        File.WriteAllText(path, json);


        // tambien guardamos CSV simple
        SaveCsv(path + ".csv");


        Debug.Log("Datos guardados: " + path);
    }
    public static string GetSavePath()
    {
        return Path.Combine(Application.persistentDataPath, "BosqueAtencionLogs.json");
    }


    void SaveCsv(string path)
    {
        List<string> lines = new List<string>();
        lines.Add("trial, instruction, spawnedCount, targetCount, trialDuration, selectionIndex, species, correct, timeSinceTrialStart");
        for (int i = 0; i < session.trials.Count; i++)
        {
            var t = session.trials[i];
            for (int j = 0; j < t.selections.Count; j++)
            {
                var s = t.selections[j];
                lines.Add(string.Format("{0},\"{1}\",{2},{3},{4},{5},{6},{7},{8}", t.trialNumber, t.instruction, t.spawnedCount, t.targetCount, t.trialDuration, j + 1, s.species, s.correct ? 1 : 0, s.timeSinceTrialStart));
            }
        }
        File.WriteAllLines(path, lines);
    }
}

