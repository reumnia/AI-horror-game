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
    [SerializeField] private int _spawnAttempts = 12;
    [SerializeField] private bool _autoStart;

    private Coroutine _spawnCoroutine;
    private NavMeshPath _path;

    private void Awake()
    {
        _path = new NavMeshPath();
    }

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
        if (target == null || target.IsHiding || target.IsDead)
        {
            return false;
        }

        if (!TryFindSpawnPoint(target.transform, out Vector3 spawnPoint))
        {
            Debug.LogWarning("Tidak ada titik spawn hantu yang valid di sekitar pemain.", this);
            return false;
        }

        NavMeshAgent agent = _aiController.NavMeshAgent;
        var brain = _aiController.BehaviorGraphAgent;

        agent.enabled = false;
        brain.enabled = false;

        _aiController.gameObject.SetActive(true);
        _aiController.transform.position = spawnPoint;

        Vector3 lookPoint = target.transform.position;
        lookPoint.y = spawnPoint.y;
        _aiController.transform.LookAt(lookPoint);

        agent.enabled = true;
        agent.Warp(spawnPoint);

        if (!agent.isOnNavMesh)
        {
            Debug.LogWarning("Hantu gagal ditempatkan di NavMesh pada " + spawnPoint, _aiController);
            agent.enabled = false;
            _aiController.gameObject.SetActive(false);
            return false;
        }

        agent.isStopped = false;
        agent.ResetPath();

        _aiController.SightPerception.SetLastSeenPosition(target.transform.position);
        brain.enabled = true;
        return true;
    }

    private bool TryFindSpawnPoint(Transform player, out Vector3 spawnPoint)
    {
        Vector3 playerPosition = player.position;
        Vector3 behind = -player.forward;
        behind.y = 0f;
        if (behind.sqrMagnitude < 0.0001f)
        {
            behind = Vector3.back;
        }
        behind.Normalize();

        Vector3 destination = playerPosition;
        if (NavMesh.SamplePosition(playerPosition, out NavMeshHit playerHit, 3f, NavMesh.AllAreas))
        {
            destination = playerHit.position;
        }

        int rearAttempts = Mathf.Max(1, _spawnAttempts / 2);
        for (int i = 0; i < _spawnAttempts; i++)
        {
            float angle = i < rearAttempts ? Random.Range(-70f, 70f) : Random.Range(-180f, 180f);
            float distance = Random.Range(_minSpawnDistance, _maxSpawnDistance);
            Vector3 candidate = playerPosition + Quaternion.Euler(0f, angle, 0f) * behind * distance;

            if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, _navMeshSearchRadius, NavMesh.AllAreas))
            {
                continue;
            }

            Vector3 flat = hit.position - playerPosition;
            flat.y = 0f;
            if (flat.magnitude < _minSpawnDistance * 0.8f)
            {
                continue;
            }

            if (!NavMesh.CalculatePath(hit.position, destination, NavMesh.AllAreas, _path)
                || _path.status != NavMeshPathStatus.PathComplete)
            {
                continue;
            }

            spawnPoint = hit.position;
            return true;
        }

        spawnPoint = Vector3.zero;
        return false;
    }
}
