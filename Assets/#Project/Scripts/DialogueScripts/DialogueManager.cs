using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
// using UnityEditor.XR;
// using System.Runtime.InteropServices;
// using System.Xml.Linq;
// // using Unity.Android.Gradle;
// using System.Runtime.ExceptionServices;
// using UnityEngine.PlayerLoop;
// using JetBrains.Annotations;
// using Unity.VisualScripting;
// using NUnit.Framework.Constraints;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance; 
    [Header("UI References")]
    public Image portrait;
    public TMP_Text actorName;
    public TMP_Text dialogueText;
    public bool activeDialogue;
    private DialogueSO currentDialogue;
    public Button[] choiceButtons;
    private int dialogueIndex = 0;
    [SerializeField] private PlayerStateMachine stateMachine;
    [SerializeField] private GameObject cluesPage;
    private TalkableNPC currentNPC;

    public Button closeDialogueCanvas;
    private Button currentTalkButton;
    private string currentClue;

    private void Awake() // check wether Instance already exists at awake / or destroy.
    {
        gameObject.SetActive(false); // désactiver le dialogueCanvas
        if (Instance == null)
            Instance = this; // Instance variable contains this one
        else 
            Destroy(gameObject); // pour supprimer s'il n'y a pas d'instance

        foreach(Button button in choiceButtons)
        {
            button.gameObject.SetActive(false); // hide buttons at first
        }
    }


    public void StartDialogue(DialogueSO dialogueSO, TalkableNPC npc)
    {
        if (npc.alreadyReadDialogue == false)
        {
            closeDialogueCanvas.gameObject.SetActive(false);
        }
        currentNPC = npc;
        if (npc.alreadyChosenOption == false) // si les options n'ont pas été cliquées
        {
            currentDialogue = dialogueSO; // utilise le SO "racine" du NPC(param de TalkButton), sinon, utilise le followup
        }
        else if (npc.alreadyReadDialogue == true)
        {
            currentDialogue = dialogueSO;
        }
        if (currentTalkButton == null)
        {
            currentTalkButton = currentNPC.GetComponentInChildren<Button>();
        }
        activeDialogue = true;
        ShowDialogue();
    }

    private void ShowDialogue() // cette méthode est appelée pour chaque ligne du dialogueSO que StartDialogue vient de passer en paramêtre.
    {
        if(dialogueIndex < currentDialogue.lines.Length) // vérifier s'il reste une ligne à afficher avant les options
        {
            gameObject.SetActive(true); // activer le dialogueCanvas (c'est déjà fait au deuxième passage)
            Debug.Log($" show dialogue = {currentDialogue}, longueur : {currentDialogue.lines.Length}");
            currentTalkButton.gameObject.SetActive(true); //garder le bouton Parler actif pour terminer le dialogue après les options.
            DialogueLine line = currentDialogue.lines[dialogueIndex];
            portrait.sprite = line.speaker.portrait; 
            actorName.text = line.speaker.actorName;
            TypeWriterMachine.Instance.Show(line.text, dialogueText);
            dialogueIndex++;
        }
        else
        {
            Debug.Log($"ShowDialogue : plus de lignes");
            ShowChoices();
        }
    }

    private void ShowChoices()
    {
        
        if(currentDialogue.options.Length > 0) // il y a des options
        {
            for (int i = 0; i < currentDialogue.options.Length; i++) // Pour chaque option, la right et la false 
            {
                DialogueOption thisOption = currentDialogue.options[i]; // stocker le SO de l'option (type, ligne, nextdialogue, clue)
                string optionClue = thisOption.clue;
                currentClue = thisOption.clue;
                choiceButtons[i].GetComponentInChildren<TMP_Text>().text = thisOption.optionText;
                choiceButtons[i].gameObject.SetActive(true);
                choiceButtons[i].onClick.RemoveAllListeners();
                choiceButtons[i].onClick.AddListener(() =>
                {
                    ChooseOption(thisOption.nextDialogue, optionClue);
                    currentNPC.alreadyChosenOption = true; // Pour que Start connaisse le stade de lecture du dial
                });
                    
                currentTalkButton.gameObject.SetActive(false);

            }
        }
        else // plus d'options (dans le cas ou )
        {
            Debug.Log($"ShowChoices : pas/plus d'options");
            //followUpDialogue = null;
            ChooseOption(null, currentClue); 
        }
    }

    private void ChooseOption(DialogueSO followUpDialogue, string optionClue) // attribuer le follow up à l'option cliquée
    {
        Debug.Log($"ChooseOption followup : {followUpDialogue}");
        if(followUpDialogue == null && currentNPC.alreadyChosenOption == true)
        {
            Debug.Log($"ChooseOption : pas de followup + option already chosen, calling Enddial");
            closeDialogueCanvas.gameObject.SetActive(true); 
            closeDialogueCanvas.onClick.RemoveAllListeners();
            closeDialogueCanvas.onClick.AddListener(() =>
            {
                EndDialogue(currentClue);
            });
        }
        else
        {
            string clueForCard = optionClue;
            InitializeDialogue();
            StartDialogue(followUpDialogue, currentNPC);
            Debug.Log($"followupDialogue :{followUpDialogue}");
            if (currentNPC.alreadyReadDialogue == false)
            {
                choiceButtons[0].gameObject.SetActive(false);
                choiceButtons[1].gameObject.SetActive(false);
                choiceButtons[0].onClick.RemoveAllListeners();
                closeDialogueCanvas.gameObject.SetActive(true); 
                closeDialogueCanvas.onClick.RemoveAllListeners();
                closeDialogueCanvas.onClick.AddListener(() =>
                {
                    EndDialogue(clueForCard);
                });
            }

        }

    }

    private void InitializeDialogue()
    {
        dialogueIndex = 0;
    }

    private void EndDialogue(string clueForCard)
    {
        currentTalkButton.gameObject.SetActive(true);
        Debug.Log($"endialogue : {clueForCard}");
        dialogueIndex = 0;
        activeDialogue = false;
        gameObject.SetActive(false); // désactiver le dialogueCanvas
        if (currentNPC.alreadyReadDialogue == false) 
        {
            JournalManager.Instance.CreateCard(clueForCard);
            JournalManager.Instance.OpenJournal(cluesPage);
        }
        else
        {
            stateMachine.SwitchState(PlayerStateMachine.PlayerStates.Walk);
        }
        
        currentNPC.alreadyReadDialogue = true;
        currentTalkButton = null;
        currentClue = null;
    }
}
