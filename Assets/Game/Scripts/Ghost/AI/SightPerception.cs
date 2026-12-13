using UnityEngine;
using UnityEngine.AI;

public class SightPerception : MonoBehaviour
{
    [SerializeField] private Transform _eyePosition;
    [SerializeField] private Transform _target;
    [SerializeField] private float _viewDistance = 10f;
    [SerializeField] private float _viewAngle = 70f;
    [SerializeField] private float _checkInterval = 0.1f;
    [SerializeField] private float _navMeshSnapRadius = 3f;
    [SerializeField] private float _targetHeight = 1f;
    [SerializeField] private float _closeAwarenessRadius = 3f;
    [SerializeField] private float _loseSightDelay = 0.75f;
    [SerializeField] LayerMask _targetLayer;
    [SerializeField] LayerMask _obstacleLayer;

    public bool CanSeePlayer { get; private set; }
    public Vector3 LastSeenPosition { get; private set; }

    private float _timer;
    private float _lastSeenTime = float.NegativeInfinity;
    private PlayerCharacter _player;

    private void Awake()
    {
        if (_target != null)
        {
            _player = _target.GetComponentInParent<PlayerCharacter>();
        }
    }

    private void Update()
    {
        _timer -= Time.deltaTime;
        if (_timer > 0f)
        {
            return;
        }
        _timer = _checkInterval;

        if (_player != null && _player.IsHiding)
        {
            _lastSeenTime = float.NegativeInfinity;
        }
        else if (CheckSight())
        {
            _lastSeenTime = Time.time;
            LastSeenPosition = SnapToNavMesh(_target.position);
        }

        CanSeePlayer = Time.time - _lastSeenTime <= _loseSightDelay;
    }

    public void SetLastSeenPosition(Vector3 position)
    {
        LastSeenPosition = SnapToNavMesh(position);
        CanSeePlayer = false;
        _lastSeenTime = float.NegativeInfinity;
    }

    private Vector3 SnapToNavMesh(Vector3 position)
    {
        if (NavMesh.SamplePosition(position, out NavMeshHit hit, _navMeshSnapRadius, NavMesh.AllAreas))
        {
            return hit.position;
        }
        return position;
    }

    public bool CheckSight()
    {
        if (_target == null || _eyePosition == null)
        {
            return false;
        }

        if (_player != null && _player.IsHiding)
        {
            return false;
        }

        Vector3 targetPoint = _target.position + Vector3.up * _targetHeight;
        Vector3 dirToTarget = targetPoint - _eyePosition.position;
        float distance = dirToTarget.magnitude;
        if (distance < 0.01f)
        {
            return true;
        }

        if (distance > _viewDistance)
        {
            return false;
        }

        bool isClose = distance <= _closeAwarenessRadius;
        if (!isClose && Vector3.Angle(_eyePosition.forward, dirToTarget) > _viewAngle * 0.5f)
        {
            return false;
        }

        int combinedMask = _targetLayer | _obstacleLayer;
        if (Physics.Raycast(_eyePosition.position, dirToTarget / distance, out RaycastHit hit, _viewDistance, combinedMask))
        {
            return hit.transform == _target || hit.transform.IsChildOf(_target);
        }
        return false;
    }

    private void OnDrawGizmos()
    {
        if (_eyePosition == null)
        {
            return;
        }

        Gizmos.color = CanSeePlayer ? Color.green : Color.red;
        Gizmos.DrawWireSphere(_eyePosition.position, _viewDistance);

        Vector3 left = Quaternion.Euler(0, -_viewAngle / 2, 0) * _eyePosition.forward;
        Vector3 right = Quaternion.Euler(0, _viewAngle / 2, 0) * _eyePosition.forward;

        Gizmos.DrawRay(_eyePosition.position, left * _viewDistance);
        Gizmos.DrawRay(_eyePosition.position, right * _viewDistance);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(_eyePosition.position, _closeAwarenessRadius);
    }
}
