using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class InstructionTemplate
{
    public string instructionText; // plantilla: "Encuentra SOLO los {species}"
    public string speciesKey; // "Rabbit", "Fox" (debe coincidir con speciesName)
    public bool selectMovingOnly = false;
}


public class Instruction
{
    public string instructionText;
    public string targetSpecies;
    public bool selectMovingOnly;
}


public class InstructionManager : MonoBehaviour
{
    public List<InstructionTemplate> templates;


    public Instruction GetNextInstruction()
    {
        if (templates == null || templates.Count == 0)
        {
            // default
            return new Instruction { instructionText = "Encuentra SOLO los conejos", targetSpecies = "Rabbit", selectMovingOnly = false };
        }


        var t = templates[Random.Range(0, templates.Count)];
        return new Instruction { instructionText = t.instructionText, targetSpecies = t.speciesKey, selectMovingOnly = t.selectMovingOnly };
    }
}