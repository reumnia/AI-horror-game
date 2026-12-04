using System.Collections;
using UnityEngine;

public class RigidBodyForItem : MonoBehaviour
{
    [SerializeField] private float _maxSettleTime = 2f;
    [SerializeField] private float _stillSpeed = 0.01f;
    [SerializeField] private float _stillDuration = 0.2f;

    private Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private IEnumerator Start()
    {
        _rb.isKinematic = false;
        _rb.useGravity = true;

        float elapsed = 0f;
        float stillTimer = 0f;

        while (elapsed < _maxSettleTime)
        {
            elapsed += Time.deltaTime;
            if (_rb.linearVelocity.magnitude < _stillSpeed && _rb.angularVelocity.magnitude < _stillSpeed)
            {
                stillTimer += Time.deltaTime;
            }
            else
            {
                stillTimer = 0f;
            }
            if (stillTimer >= _stillDuration)
            {
                break;
            }
            yield return null;

        }_rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        _rb.isKinematic = true;
    }
}
