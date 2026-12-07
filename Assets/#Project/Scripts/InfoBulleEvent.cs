using TMPro;
using UnityEngine;

public class InfoBulleEvent : MonoBehaviour
{
    private TMP_Text textBox;

    public ScreenTransition transition;
    void Awake()
    {
        gameObject.SetActive(false);
    }

    public void ShowInfo(InfoSO infoText)
    {
        textBox = gameObject.GetComponentInChildren<TMP_Text>();
        textBox.text = infoText.mainContent;
        gameObject.SetActive(true);
    }

    public void TriggerTransition(string sceneName)
    {
        //transition.gameObject.SetActive(true);
        transition.TransitionTo(sceneName);
    }

}
