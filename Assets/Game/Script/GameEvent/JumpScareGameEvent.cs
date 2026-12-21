using UnityEngine;
using System.Collections;

public class JumpScareGameEvent : GameEventBase
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameObject _ghostObject;
    [SerializeField] private Transform _player;
    [SerializeField] private float _distanceGhost = 1f;
    [SerializeField] private float _jumpScareDuration = 5f;
    [SerializeField] private bool _isDestroyAfterFinished;

    public override void Trigger()
    {
        if(_ghostObject != null)
        {
            _ghostObject.SetActive(true);

            Vector3 targetPosition = _player.position;
            targetPosition.y = _ghostObject.transform.position.y;
            _ghostObject.transform.LookAt(targetPosition);

            StartCoroutine(HideGhostAfterDuration());
        }
        base.Trigger();
    }

    public override void Finish()
    {
        if(_ghostObject != null && _isDestroyAfterFinished == true)
        {
            Destroy(_ghostObject);
        }
        base.Finish();
    }

     private IEnumerator HideGhostAfterDuration()
    {
        yield return new WaitForSeconds(_jumpScareDuration);

        Finish();
    }
}
