using UnityEngine;

[CreateAssetMenu(fileName = "InfoSO", menuName = "InfoEvent")]
public class InfoSO : ScriptableObject
{
    [TextArea(3,5)] public string mainContent;
    public bool seeOnce;
    public bool allreadySeen = false;

}
