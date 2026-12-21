using UnityEngine;

public class RadioSound : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    
    public void PlayAudioRadio()
    {
        _audioSource.Play();
    }

    public void StopAudioRadio()
    {
        _audioSource.Stop();
    }

}
