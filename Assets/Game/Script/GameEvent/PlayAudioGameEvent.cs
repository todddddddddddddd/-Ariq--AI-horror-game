using UnityEngine;
using System.Collections;

public class PlayAudioGameEvent : GameEventBase
{
    [SerializeField] private AudioSource _bgmAudio;
    [SerializeField] private AudioSource _sfxAudio;
    [SerializeField] private float _duration = 4f;

    public override void Trigger()
    {
        if(_bgmAudio != null)
        {
            _bgmAudio.Stop();
        }
        if(_sfxAudio != null)
        {
            _sfxAudio.Play();

            StartCoroutine(MusicOnAfterDuration());
        }
        base.Trigger();
    }

    public override void Finish()
    {
        if(_sfxAudio != null)
        {
            _sfxAudio.Stop();
        }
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
