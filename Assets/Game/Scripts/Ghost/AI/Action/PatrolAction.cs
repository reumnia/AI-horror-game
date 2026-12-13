using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Patrol", story: "[AI] patrols for [Duration] seconds", category: "Action", id: "d5568bc8f654470eb55de1614bdb37d7")]
public partial class PatrolAction : Action
{
    [SerializeReference] public BlackboardVariable<GhostAIController> AI;
    [SerializeReference] public BlackboardVariable<float> Duration = new BlackboardVariable<float>(15f);
    [SerializeReference] public BlackboardVariable<float> Speed = new BlackboardVariable<float>(2f);
    [SerializeReference] public BlackboardVariable<float> PatrolRadius = new BlackboardVariable<float>(10f);
    [SerializeReference] public BlackboardVariable<float> PauseMin = new BlackboardVariable<float>(1f);
    [SerializeReference] public BlackboardVariable<float> PauseMax = new BlackboardVariable<float>(3f);
    [SerializeReference] public BlackboardVariable<string> AnimatorSpeedParam = new BlackboardVariable<string>("Velocity");

    private const float ArriveDistance = 0.6f;
    private const float StuckTime = 2f;
    private const float MinMoveSpeed = 0.15f;
    private const float LookAngle = 50f;
    private const float LookTurnSpeed = 2.2f;
    private const int RandomAttempts = 8;

    private NavMeshAgent m_Agent;
    private Transform m_BodyTransform;
    private Animator m_Animator;
    private Vector3 m_Center;
    private float m_EndTime;
    private float m_PauseUntil;
    private float m_PauseDuration;
    private float m_StuckTimer;
    private float m_LookBaseYaw;
    private int m_WaypointIndex;
    private bool m_HasDestination;
    private bool m_IsPausing;

    protected override Status OnStart()
    {
        if (AI.Value == null || AI.Value.NavMeshAgent == null)
        {
            return Status.Failure;
        }

        m_Agent = AI.Value.NavMeshAgent;
        if (!IsAgentReady())
        {
            return Status.Failure;
        }

        if (ShouldAbortForPlayer())
        {
            return Status.Failure;
        }

        m_BodyTransform = AI.Value.transform;
        m_Animator = AI.Value.GetComponentInChildren<Animator>();
        m_Agent.speed = Speed.Value;
        m_Center = m_BodyTransform.position;
        m_EndTime = Duration.Value > 0f ? Time.time + Duration.Value : float.PositiveInfinity;
        m_PauseUntil = 0f;
        m_PauseDuration = 0f;
        m_StuckTimer = 0f;
        m_HasDestination = false;
        m_IsPausing = false;
        m_WaypointIndex = FindNearestWaypoint();
        BeginPause(0.5f);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (!IsAgentReady())
        {
            return Status.Failure;
        }

        if (ShouldAbortForPlayer())
        {
            EndPause();
            m_Agent.ResetPath();
            return Status.Failure;
        }

        m_Agent.speed = Speed.Value;

        if (Time.time >= m_EndTime)
        {
            return Status.Success;
        }

        if (!m_HasDestination)
        {
            if (!m_IsPausing)
            {
                BeginPause(1f);
            }

            UpdateLookAround();

            if (Time.time >= m_PauseUntil)
            {
                EndPause();
                m_HasDestination = TrySetNextDestination();
                m_StuckTimer = 0f;
                if (!m_HasDestination)
                {
                    BeginPause(1f);
                }
            }
        }
        else if (!m_Agent.pathPending && m_Agent.remainingDistance <= ArriveDistance)
        {
            m_HasDestination = false;
            float pauseMin = Mathf.Max(0f, PauseMin.Value);
            float pauseMax = Mathf.Max(pauseMin, PauseMax.Value);
            float chosenPause = UnityEngine.Random.Range(pauseMin, pauseMax);
            if (IsAgentReady())
            {
                m_Agent.ResetPath();
            }
            BeginPause(chosenPause);
        }
        else if (m_Agent.velocity.sqrMagnitude < 0.01f)
        {
            m_StuckTimer += Time.deltaTime;
            if (m_StuckTimer >= StuckTime)
            {
                m_HasDestination = false;
                m_StuckTimer = 0f;
                if (IsAgentReady())
                {
                    m_Agent.ResetPath();
                }
                BeginPause(1f);
            }
            else
            {
                UpdateAnimator(0f);
            }
        }
        else
        {
            m_StuckTimer = 0f;
            if (m_IsPausing)
            {
                EndPause();
            }
            UpdateAnimator(m_Agent.velocity.magnitude);
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
        EndPause();
        if (IsAgentReady())
        {
            m_Agent.speed = Speed.Value;
            m_Agent.ResetPath();
        }
        UpdateAnimator(0f);
        m_Agent = null;
        m_BodyTransform = null;
        m_Animator = null;
    }

    private bool ShouldAbortForPlayer()
    {
        GhostAIController controller = AI.Value;
        if (controller == null || controller.Target == null)
        {
            return false;
        }

        PlayerCharacter target = controller.Target;
        if (target.IsHiding || target.IsDead)
        {
            return false;
        }

        return controller.SightPerception != null && controller.SightPerception.CanSeePlayer;
    }

    private bool IsAgentReady()
    {
        return m_Agent != null && m_Agent.isActiveAndEnabled && m_Agent.isOnNavMesh;
    }

    private void BeginPause(float duration)
    {
        m_IsPausing = true;
        m_PauseDuration = Mathf.Max(0.05f, duration);
        m_PauseUntil = Time.time + m_PauseDuration;
        m_LookBaseYaw = m_BodyTransform != null ? m_BodyTransform.eulerAngles.y : m_Agent.transform.eulerAngles.y;

        if (IsAgentReady())
        {
            m_Agent.isStopped = true;
            m_Agent.updateRotation = false;
            m_Agent.velocity = Vector3.zero;
        }

        UpdateAnimator(0f);
    }

    private void EndPause()
    {
        m_IsPausing = false;
        if (IsAgentReady())
        {
            m_Agent.updateRotation = true;
            m_Agent.isStopped = false;
        }
    }

    private void UpdateLookAround()
    {
        UpdateAnimator(0f);
        if (m_BodyTransform == null)
        {
            return;
        }

        float elapsed = Mathf.Max(0f, m_PauseDuration - Mathf.Max(0f, m_PauseUntil - Time.time));
        float wave = Mathf.Sin((elapsed / m_PauseDuration) * Mathf.PI * 2f);
        float targetYaw = m_LookBaseYaw + (wave * LookAngle);
        Quaternion targetRotation = Quaternion.Euler(0f, targetYaw, 0f);
        m_BodyTransform.rotation = Quaternion.Slerp(m_BodyTransform.rotation, targetRotation, Time.deltaTime * LookTurnSpeed);
    }

    private int FindNearestWaypoint()
    {
        Transform[] points = AI.Value.PatrolPoints;
        if (points == null || points.Length == 0)
        {
            return 0;
        }

        int best = 0;
        float bestSqrDistance = float.MaxValue;
        Vector3 origin = m_BodyTransform != null ? m_BodyTransform.position : m_Agent.transform.position;
        for (int i = 0; i < points.Length; i++)
        {
            if (points[i] == null)
            {
                continue;
            }
            float sqrDistance = (points[i].position - origin).sqrMagnitude;
            if (sqrDistance < bestSqrDistance)
            {
                bestSqrDistance = sqrDistance;
                best = i;
            }
        }
        return best;
    }

    private bool TrySetNextDestination()
    {
        if (!IsAgentReady())
        {
            return false;
        }

        Transform[] points = AI.Value.PatrolPoints;
        if (points != null && points.Length > 0)
        {
            for (int i = 0; i < points.Length; i++)
            {
                Transform point = points[m_WaypointIndex % points.Length];
                m_WaypointIndex = (m_WaypointIndex + 1) % points.Length;
                if (point == null)
                {
                    continue;
                }
                if (NavMesh.SamplePosition(point.position, out NavMeshHit waypointHit, 2f, NavMesh.AllAreas)
                    && m_Agent.SetDestination(waypointHit.position))
                {
                    return true;
                }
            }
            return false;
        }

        Vector3 currentPos = m_BodyTransform != null ? m_BodyTransform.position : m_Agent.transform.position;
        for (int i = 0; i < RandomAttempts; i++)
        {
            Vector2 offset = UnityEngine.Random.insideUnitCircle * PatrolRadius.Value;
            Vector3 candidate = m_Center + new Vector3(offset.x, 0f, offset.y);
            if ((candidate - currentPos).sqrMagnitude < 4f)
            {
                continue;
            }
            if (NavMesh.SamplePosition(candidate, out NavMeshHit randomHit, 2f, NavMesh.AllAreas)
                && m_Agent.SetDestination(randomHit.position))
            {
                return true;
            }
        }
        return false;
    }

    private void UpdateAnimator(float speed)
    {
        if (m_Animator == null || string.IsNullOrEmpty(AnimatorSpeedParam.Value))
        {
            return;
        }
        float finalSpeed = (IsAgentReady() && m_Agent.isStopped) || speed < MinMoveSpeed ? 0f : speed;
        m_Animator.SetFloat(AnimatorSpeedParam.Value, finalSpeed);
    }
}