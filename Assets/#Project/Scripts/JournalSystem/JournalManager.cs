using System.Collections.Generic;
using System.ComponentModel.Design;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;


public class JournalManager : MonoBehaviour
{
    public static JournalManager Instance { get; private set; }

    [SerializeField] private PlayerStateMachine stateMachine;
    private PlayerStateMachine.PlayerStates journal;
    private PlayerStateMachine.PlayerStates walk;
    private PlayerStateMachine.PlayerStates accusation;
    [SerializeField] private GameObject page1Content;
    [SerializeField] private GameObject page2Content;
    //[SerializeField] private GameObject closeButton;
    List<GameObject> journalPages = new();
    [SerializeField] private Transform gridParentChapter1;
    [SerializeField] private Transform gridParentChapter2; 
    [SerializeField] private ClueCard cardPrefab;
    [SerializeField] private InfoSO currentInfo;
    private GameObject currentpage;
    private int cardCount;

    [SerializeField] private InfoBulleEvent infoBulleEvent;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        journalPages.Add(page1Content); // ajouter les page 1 et 2 à la liste des pages pour chgt de pages
        journalPages.Add(page2Content);

        journal = PlayerStateMachine.PlayerStates.Journal;
        walk = PlayerStateMachine.PlayerStates.Walk;
        accusation = PlayerStateMachine.PlayerStates.Accusation;

        gameObject.SetActive(false);
        //currentpage = page1Content;
        foreach(GameObject page in journalPages)
        {
            page.SetActive(false);
        }

        if (CardData.cluesList.Count > 0)
        {
            Debug.Log("Instanciation des cartes du chap 1");
            foreach(string clue in CardData.cluesList)
            {
                ClueCard cardprefab = Instantiate(cardPrefab, gridParentChapter1);
                cardprefab.FillCard(clue);
            }
        }
    }
    public void OpenJournal(GameObject targetPage) // méthode propre au manager, le state en comporte une autre.
    {
        Debug.LogError("clic reçu");
        stateMachine.SwitchState(journal);

        foreach (GameObject page in journalPages)
        {
            if (page == targetPage){
                page.SetActive(true);
                currentpage = page;
            }
            else
            {
                page.SetActive(false);
            }
        }
    }

    public void CloseJournal()
    {
        gameObject.SetActive(false);
        stateMachine.SwitchState(walk);
    }


    public void TurnPage() // Afficher le contenu tantôt d'une page, tantôt de l'autre
    {
        if (currentpage == page1Content) // vers page2
        {
            page1Content.SetActive(false);
            page2Content.SetActive(true);
            currentpage = page2Content;
        }
        else if (currentpage == page2Content) // vers page1
        {
            page1Content.SetActive(true);
            page2Content.SetActive(false);
            currentpage = page1Content;
        }
    }

    public void CreateCard(string clue)
    {
        string thisclue = clue;
        Scene activeScene = SceneManager.GetActiveScene();
        Debug.Log(activeScene.name);
        if (activeScene.name == "Chapter 1")
        {
            ClueCard card = Instantiate(cardPrefab, gridParentChapter1);
            card.FillCard(thisclue);
        }
        else if (activeScene.name == "Chapter 2")
        {
            ClueCard card = Instantiate(cardPrefab, gridParentChapter2);
            card.FillCard(thisclue);
        }
        cardCount++;
        // cardCount = 4;
        if(cardCount == 4)
        {
            infoBulleEvent.ShowInfo(currentInfo);
        }
    }

    public void AccusationTrigger()
    {
        stateMachine.SwitchState(accusation);
    }

}
