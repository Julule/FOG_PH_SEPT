using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Player_Journal : Player_Talk
{
    [SerializeField] private GameObject journalCanvas;
    [SerializeField] private GameObject page1;



    void OnEnable()
    {
        // Freeze();
        // Debug.LogError("journal satte enabled, après freeze)");

        Debug.LogError("1 - avant Freeze");
        try { Freeze(); }
        catch (System.Exception e) { Debug.LogError(e.ToString()); }
        Debug.LogError("2 - après Freeze");

        journalCanvas.gameObject.SetActive(true);
        openJournalButton.gameObject.SetActive(false);
        stateSource.Play();
    }

    void OnDisable()
    {
        stateSource.Stop();
    }

}
