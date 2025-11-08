using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;


public class NivelSelector : MonoBehaviour
{
    public GameObject nivelButtonPreFab;
    public Transform buttonContainer;
    public int totalLevels = 5;
    // Start is called before the first frame update
    void Start()
    {
        GenerateLevelButtons();
    
    }
    void GenerateLevelButtons()
    {
        for (int i = 1; i < totalLevels; i++) 
        {
            GameObject buttonObj = Instantiate(nivelButtonPreFab, buttonContainer);
            buttonObj.GetComponentInChildren<TextMeshProUGUI>().text = "Nivel " + i;

            int levelIndex = i;
            buttonObj.GetComponent<Button>().onClick.AddListener(() =>
            {
            SceneManager.LoadScene("Nivel_" + levelIndex);
            });
        }
    }
}
