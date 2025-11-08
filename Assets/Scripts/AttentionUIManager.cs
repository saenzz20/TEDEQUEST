using UnityEngine;
using UnityEngine.UI;


public class AttentionUIManager : MonoBehaviour
{
    public Text instructionText;
    public Text timerText;
    public Text messageText;


    public Text scoreText;


    public void ShowInstruction(string text)
    {
        if (instructionText != null) instructionText.text = text;
    }


    public void UpdateTimer(float remaining)
    {
        if (timerText != null) timerText.text = "Tiempo: " + Mathf.CeilToInt(remaining).ToString();
    }


    public void ShowMessage(string text)
    {
        if (messageText != null) messageText.text = text;
    }


    public void HideMessage()
    {
        if (messageText != null) messageText.text = "";
    }


    public void PlaySelectionFeedback(bool correct)
    {
        // aquí puedes reproducir sonidos o animaciones
        if (correct) ShowMessage("Acierto!"); else ShowMessage("Error");
        // desaparece mensaje rapido
        CancelInvoke(nameof(HideMessage));
        Invoke(nameof(HideMessage), 0.7f);
    }
}