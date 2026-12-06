using UnityEngine;

public class SoundSystem : MonoBehaviour
{
    [SerializeField] private AudioSource _audioClip;
    
    public virtual void Start()
    {
        _audioClip.Play();
    }
}
