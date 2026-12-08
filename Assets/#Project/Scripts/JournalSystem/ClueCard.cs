using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class ClueCard : MonoBehaviour
{
    private TMP_Text clueText;

    public void FillCard(string clue)
    {
        clueText = GetComponentInChildren<TMP_Text>();
        clueText.text = clue;
        Scene currentScene = SceneManager.GetActiveScene();
        if (currentScene.name == "Chapter 1")
        {
            CardData.cluesList.Add(clue);
        }
        Debug.Log(CardData.cluesList.Count);
    }
}
