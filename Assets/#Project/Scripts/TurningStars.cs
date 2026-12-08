using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TurningStars : MonoBehaviour
{
    [SerializeField] float turningDegrees;
    [SerializeField] float turningSpeed;
    float starsRotationY;
    [SerializeField] InfoSO startText;
    [SerializeField] private InfoBulleEvent infoBulleEvent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //starsRotationY = transform.rotation.y;
        Scene currentScene = SceneManager.GetActiveScene();
        if (currentScene.name == "Chapter 1")
        {
            infoBulleEvent.ShowInfo(startText);
        }
    }
    void Update()
    {
        //Debug.Log($"{transform.rotation.y}");
        //starsRotationY = starsRotationY * speed * Time.deltaTime;

        starsRotationY = turningDegrees * (turningSpeed*Time.deltaTime);
        transform.Rotate(0f, starsRotationY, 0f);

    }

}
