using UnityEngine;

public class OpenClose : MonoBehaviour
{
    public bool isOpen;

    void Awake()
    {
        gameObject.SetActive(false);
        isOpen = false;
    }
    public void OpenCloseToggle()
    {
        if (isOpen == true)
        {
            gameObject.SetActive(false);
            isOpen = false;
        }
        else if (isOpen == false){
            gameObject.SetActive(true);
            isOpen = true;
        };


    }
}
