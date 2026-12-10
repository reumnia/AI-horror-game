using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class GhostSpawner : MonoBehaviour
{
    [SerializeField] private GhostAIController _aiController;
    [SerializeField] private float _minSpawnDelay = 5f;
    [SerializeField] private float _maxSpawnDelay = 8f;
    [SerializeField] private float _minSpawnDistance = 3f;
    [SerializeField] private float _maxSpawnDistance = 5f;
    [SerializeField] private float _navMeshSearchRadius = 2f;
    [SerializeField] private bool _autoStart;
    private Coroutine _spawnCoroutine;

    private void Start()
    {
        if (_autoStart)
        {
            RestartSpawn();
        }
    }

    public void RestartSpawn()
    {
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
        }
        _spawnCoroutine = StartCoroutine(StartSpawn());
    }
    public IEnumerator StartSpawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(_minSpawnDelay, _maxSpawnDelay));
            if (TrySpawnGhost())
            {
                break;
            }
        }
        _spawnCoroutine = null;
    }

    public void SpawnGhost()
    {
        TrySpawnGhost();
    }

    private bool TrySpawnGhost()
    {
        if (_aiController.gameObject.activeSelf)
        {
            return false;
        }

        var target = _aiController.Target;
        if (target == null || target.IsHiding)
        {
            return false;
        }

        float spawnDistance = Random.Range(_minSpawnDistance, _maxSpawnDistance);
        Vector3 spawnPos = target.transform.position - target.transform.forward * spawnDistance;

        if (!NavMesh.SamplePosition(spawnPos, out NavMeshHit hit, _navMeshSearchRadius, NavMesh.AllAreas))
        {
            return false;
        }

        _aiController.gameObject.SetActive(true);
        _aiController.transform.position = hit.position;

        Vector3 lookPoint = target.transform.position;
        lookPoint.y = _aiController.transform.position.y;
        _aiController.transform.LookAt(lookPoint);

        _aiController.NavMeshAgent.enabled = true;
        _aiController.NavMeshAgent.Warp(hit.position);

        _aiController.SightPerception.SetLastSeenPosition(target.transform.position);
        _aiController.BehaviorGraphAgent.enabled = true;
        return true;
    }
}
