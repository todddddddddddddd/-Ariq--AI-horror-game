using System.Collections;
using UnityEngine;

public class RotatingDoor : Door
{
    [SerializeField] private float _openAngel;
    [SerializeField] private float _closeAngel;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private IEnumerator RotateDoor(float targetAngle)
    {
        _isAnimating = true;
        float startAngel = _doorTransform.localEulerAngles.y;
        float time = 0;

        while (time < _duration)
        {
            time = time + Time.deltaTime;
            float angle = Mathf.LerpAngle(startAngel, targetAngle, time / _duration);

            _doorTransform.localRotation = Quaternion.Euler(0f, angle, 0f);
            yield return null;
        }

        _doorTransform.localRotation = Quaternion.Euler(0f, targetAngle, 0);
        _isAnimating = false;
    }

    public override void Open()
    {
        if(_animatingDoorCoroutine != null)
        {
            StopCoroutine (_animatingDoorCoroutine);
        }

        _animatingDoorCoroutine = StartCoroutine(RotateDoor(_openAngel));

        base.Open();
    }

    public override void Close()
    {
        if(_animatingDoorCoroutine != null)
        {
            StopCoroutine(_animatingDoorCoroutine);
        }

        _animatingDoorCoroutine = StartCoroutine(RotateDoor(_closeAngel));

        base.Close();
    }
}
