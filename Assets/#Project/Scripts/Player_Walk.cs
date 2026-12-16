using UnityEngine;
using UnityEngine.SceneManagement;

public class Player_Walk : MonoBehaviour
{
    
    private PlayerMovement playerMovement;
    private Player_Talk player_Talk;

    [SerializeField] AudioSource stateSource;

    void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        Scene currentScene = SceneManager.GetActiveScene();
        if (currentScene.name == "Chapter 1")
        {
            foreach (var infoSo in Resources.FindObjectsOfTypeAll<InfoSO>())
            {
                infoSo.allreadySeen = false;
            }
        }
    }

    void OnEnable()
    {
        UnFreeze();
        player_Talk = GetComponent<Player_Journal>();
        player_Talk.openJournalButton.SetActive(true);
        stateSource.Play();
    }

    void OnDisable()
    {
        stateSource.Stop();
    }
    void UnFreeze()
    {
        playerMovement.enabled = true;
    }
}
