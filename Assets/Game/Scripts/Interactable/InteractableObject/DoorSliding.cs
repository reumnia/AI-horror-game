using System.Collections;
using UnityEngine;

public class DoorSliding : Door
{
    [SerializeField] private Vector3 _openingPosition;
    [SerializeField] private Vector3 _closingPosition;

    private Coroutine _slideRoutine;

    public override void Open()
    {
        base.Open();
        StartSliding(_openingPosition);
    }
    public override void Close()
    {
        base.Close();
        StartSliding(_closingPosition);
    }
    private void StartSliding(Vector3 targetPosition)
    {
        if (_slideRoutine != null)
        {
            StopCoroutine(_slideRoutine);
        }
        _slideRoutine = StartCoroutine(Slidedoor(targetPosition));
    }
    private IEnumerator Slidedoor(Vector3 targetPosition)
    {
        Vector3 startPosition = _doorTransform.localPosition;
        float time = 0f;
        while (time < _duration)
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / _duration);
            _doorTransform.localPosition = Vector3.Lerp(startPosition, targetPosition, t);
            yield return null;
        }
        _doorTransform.localPosition = targetPosition;
        _slideRoutine = null;
    }
}
