using System.Collections;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class ScreenTransition : MonoBehaviour
{

    [SerializeField] Material transitionMaterial;
    string transitionProperty = "_Transition";
    [SerializeField] float duration;

    public UnityEvent onFadeInDone; // pour trigger le fade out

    [SerializeField] Texture2D fadeInTexture;
    [SerializeField] Texture2D fadeOutTexture;

    private bool stateChap1;


    string textureProperty = "_Texture";
    float _transition;
    public float Transition {
        get {return _transition ;}
        set{
            if(_transition != value)
            {
                _transition = value;
                transitionMaterial.SetFloat(transitionProperty, value);
            }
            }
    }
    void Start()
    {
        if (stateChap1 == true)
        {
            
        }
        else
        {
            Transition = 1f;
            StartCoroutine(FadeIn());
        }
    }

    IEnumerator FadeIn()
    {
        transitionMaterial.SetTexture(textureProperty, fadeInTexture);
        while (Transition > 0)
        {
            Transition -= Time.deltaTime / duration;
            yield return true;
        }

        Transition = 0;
        onFadeInDone?.Invoke();
    }

    public void TransitionTo(string sceneName)
    {
        StartCoroutine(FadeOut(sceneName));
    }
    IEnumerator FadeOut(string sceneName)
    {
        transitionMaterial.SetTexture(textureProperty, fadeOutTexture);
        while (Transition < 1)
        {
            Transition += Time.deltaTime / duration;
            yield return true;
        }

        Transition = 1;
        SceneManager.LoadScene(sceneName);
        stateChap1 = false;
    }

}
