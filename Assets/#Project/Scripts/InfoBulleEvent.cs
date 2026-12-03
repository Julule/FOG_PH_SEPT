using TMPro;
using UnityEngine;

public class InfoBulleEvent : MonoBehaviour
{
    private TMP_Text textBox;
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

}
