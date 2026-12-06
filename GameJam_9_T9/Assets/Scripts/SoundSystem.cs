using System;
using UnityEngine;

public class SoundSystem : MonoBehaviour
{
    [SerializeField] private AudioSource _audioClip;
    
    public virtual void Play()
    {
        Debug.Log("Play() called");

        if (_audioClip == null)
        {
            Debug.LogWarning("No AudioSource assigned!");
            return;
        }

        _audioClip.Play();
    }
}
