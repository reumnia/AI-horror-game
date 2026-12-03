using System.Collections;
using UnityEngine;

public class DoorRotating : Door
{
    [SerializeField] private float _openingAngle = 100f;
    [SerializeField] private float _closingAngle = 0f;
private Coroutine _rotateRoutine;
    public override void Open()
    {
        base.Open();
        StartRotation(_openingAngle);
    }
    public override void Close()
    {
        base.Close();
        StartRotation(_closingAngle);
    }
    private void StartRotation(float targetAngle)
    {
        if (_rotateRoutine != null)
        StopCoroutine(_rotateRoutine);

        _rotateRoutine = StartCoroutine(RotateDoor(targetAngle));
    }
    private IEnumerator RotateDoor(float targetAngle)
    {
        _isAnimating = true;
        float startAngle = _doorTransform.localEulerAngles.y;
        float time = 0f;

        while(time < _duration)
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / _duration);
            _doorTransform.localRotation = Quaternion.Euler(0f, Mathf.LerpAngle(startAngle, targetAngle, t), 0f);
            yield return null;
        }
        _doorTransform.localRotation = Quaternion.Euler(0f, targetAngle, 0f);
        _isAnimating = false;
    }
}
