using System;
using UnityEngine;

public class SoundSystem
{
    [SerializeField] private AudioSource _audioClip;
    
    public virtual void Play()
    {
        _audioClip.Play();
    }
}
