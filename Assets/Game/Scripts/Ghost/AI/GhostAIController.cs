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

    public UnityEvent OnDespawn;

    public BehaviorGraphAgent BehaviorGraphAgent => _behaviorGraphAgent;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public PlayerCharacter Target => _target;
    public SightPerception SightPerception => _sightPerception;

    private Coroutine _despawnRoutine;

    public void Despawn()
    {
        if (_despawnRoutine != null)
        {
            return;
        }
        _despawnRoutine = StartCoroutine(DespawnAfterEndOfFrame());
    }

    private void OnDisable()
    {
        _despawnRoutine = null;
    }

    private IEnumerator DespawnAfterEndOfFrame()
    {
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

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerCharacter character = collision.gameObject.GetComponent<PlayerCharacter>();
            if (character != null)
            {
                character?.Death();
            }
        }
    }
}
