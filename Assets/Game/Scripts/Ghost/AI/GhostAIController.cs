using System.Collections;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class GhostAIController : MonoBehaviour
{
    [SerializeField] private BehaviorGraphAgent _behaviorGraphAgent;
    [SerializeField] private NavMeshAgent _navMeshAgent;
    [SerializeField] private PlayerCharacter _target;
    [SerializeField] private SightPerception _sightPerception;
    [SerializeField] private Animator _animator;
    [SerializeField] private string _attackTrigger = "Attack";
    [SerializeField] private string _speedParameter = "Velocity";
    [SerializeField] private float _catchDistance = 1.6f;
    [SerializeField] private Transform[] _patrolPoints;

    public UnityEvent OnDespawn;
    public UnityEvent OnCatchTarget;
    public UnityEvent OnAttackHit;

    public BehaviorGraphAgent BehaviorGraphAgent => _behaviorGraphAgent;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public PlayerCharacter Target => _target;
    public SightPerception SightPerception => _sightPerception;
    public Transform[] PatrolPoints => _patrolPoints;

    private Coroutine _despawnRoutine;
    private bool _hasCaughtTarget;

    private void Awake()
    {
        if (_animator == null)
        {
            _animator = GetComponentInChildren<Animator>();
        }
    }

    private void OnEnable()
    {
        _hasCaughtTarget = false;
    }

    private void OnDisable()
    {
        _despawnRoutine = null;
    }

    private void Update()
    {
        if (_hasCaughtTarget || _target == null)
        {
            return;
        }

        if (_target.IsHiding || _target.IsDead)
        {
            return;
        }

        Vector3 offset = _target.transform.position - transform.position;
        offset.y = 0f;
        if (offset.sqrMagnitude <= _catchDistance * _catchDistance)
        {
            CatchTarget();
        }
    }

    public void AttackHit()
    {
        OnAttackHit?.Invoke();
    }

    public void CatchTarget()
    {
        if (_hasCaughtTarget)
        {
            return;
        }
        _hasCaughtTarget = true;

        if (_navMeshAgent != null)
        {
            if (_navMeshAgent.isActiveAndEnabled && _navMeshAgent.isOnNavMesh)
            {
                _navMeshAgent.ResetPath();
                _navMeshAgent.velocity = Vector3.zero;
            }
            _navMeshAgent.enabled = false;
        }

        Rigidbody ghostRb = GetComponent<Rigidbody>();
        if (ghostRb != null)
        {
            ghostRb.linearVelocity = Vector3.zero;
            ghostRb.angularVelocity = Vector3.zero;
            ghostRb.isKinematic = true;
        }

        if (_target != null)
        {
            Vector3 lookPoint = _target.transform.position;
            lookPoint.y = transform.position.y;
            transform.LookAt(lookPoint);
        }

        if (_animator != null)
        {
            if (!string.IsNullOrEmpty(_speedParameter))
            {
                _animator.SetFloat(_speedParameter, 0f);
            }
            if (!string.IsNullOrEmpty(_attackTrigger))
            {
                _animator.SetTrigger(_attackTrigger);
            }
        }

        if (_target != null)
        {
            _target.Death();
        }

        OnCatchTarget?.Invoke();
        StartCoroutine(StopBrainNextFrame());
    }
    
    private IEnumerator StopBrainNextFrame()
    {
        yield return null;
        if (_behaviorGraphAgent != null)
        {
            _behaviorGraphAgent.enabled = false;
        }
        if (_navMeshAgent != null)
        {
            _navMeshAgent.enabled = false;
        }
    }

    public void Despawn()
    {
        if (_despawnRoutine != null)
        {
            return;
        }
        _despawnRoutine = StartCoroutine(DespawnAfterEndOfFrame());
    }

    private IEnumerator DespawnAfterEndOfFrame()
    {
        yield return null;

        if (_behaviorGraphAgent != null)
        {
            _behaviorGraphAgent.SetVariableValue("CanSeePlayer", false);
            _behaviorGraphAgent.enabled = false;
        }

        if (_navMeshAgent != null)
        {
            if (_navMeshAgent.isOnNavMesh)
            {
                _navMeshAgent.ResetPath();
            }
            _navMeshAgent.enabled = false;
        }

        OnDespawn?.Invoke();
        yield return new WaitForEndOfFrame();
        gameObject.SetActive(false);
    }
}
