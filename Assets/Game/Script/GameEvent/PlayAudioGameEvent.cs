using UnityEngine;
using System.Collections;

public class PlayAudioGameEvent : GameEventBase
{
    [SerializeField] private AudioSource _bgmAudio;
    [SerializeField] private RadioSound _radioSound;
    [SerializeField] private float _duration = 3f;

    public override void Trigger()
    {
        if(_bgmAudio != null)
        {
            _bgmAudio.Stop();
        }
        if(_radioSound != null)
        {
            _radioSound.PlayAudioRadio();

            StartCoroutine(MusicOnAfterDuration());
        }
        base.Trigger();
    }

    public override void Finish()
    {
        if(_bgmAudio != null)
        {
            _bgmAudio.Play();
        }
        base.Finish();
    }

    private IEnumerator MusicOnAfterDuration()
    {
        yield return new WaitForSeconds(_duration);
        
        Finish();
    }
}
