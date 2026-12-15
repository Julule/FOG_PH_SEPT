using System.Collections.Generic;
using UnityEngine;

public class SoundEvent : MonoBehaviour
{
    [SerializeField] public AudioSource source;
    [SerializeField] public List<AudioClip> allClips = new();
    private int i = 0;


    public void PlaySound()
    {
        source.Play();
    }


    public void PlayRandomSound()
    {
        
        if (i == allClips.Count)
        {
            i = 0;
        }
        source.Stop();
        source.PlayOneShot(allClips[i]);
        i++;
    }

    public void StopSound()
    {
        source.Stop();
    }
}
