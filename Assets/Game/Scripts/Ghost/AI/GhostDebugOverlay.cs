using System.Text;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(GhostAIController))]
public class GhostDebugOverlay : MonoBehaviour
{
    [SerializeField] private bool _visible = true;
    [SerializeField] private int _fontSize = 18;

    private GhostAIController _controller;
    private Animator _animator;
    private GUIStyle _style;
    private readonly StringBuilder _builder = new StringBuilder(512);

    private void Awake()
    {
        _controller = GetComponent<GhostAIController>();
        _animator = GetComponentInChildren<Animator>();
    }

    private void OnGUI()
    {
        if (!_visible || _controller == null)
        {
            return;
        }

        if (_style == null)
        {
            _style = new GUIStyle(GUI.skin.label);
            _style.fontSize = _fontSize;
            _style.normal.textColor = Color.yellow;
        }

        _builder.Length = 0;

        var brain = _controller.BehaviorGraphAgent;
        _builder.Append("Brain enabled: ").Append(brain != null && brain.enabled).Append('\n');

        NavMeshAgent agent = _controller.NavMeshAgent;
        if (agent == null)
        {
            _builder.Append("Agent: KOSONG\n");
        }
        else
        {
            _builder.Append("Agent aktif: ").Append(agent.isActiveAndEnabled);
            _builder.Append("  di NavMesh: ").Append(agent.isOnNavMesh).Append('\n');
            if (agent.isActiveAndEnabled && agent.isOnNavMesh)
            {
                _builder.Append("Punya path: ").Append(agent.hasPath);
                _builder.Append("  menghitung: ").Append(agent.pathPending);
                _builder.Append("  status: ").Append(agent.pathStatus).Append('\n');
                _builder.Append("Kecepatan: ").Append(agent.velocity.magnitude.ToString("F2"));
                _builder.Append("  speed: ").Append(agent.speed.ToString("F2"));
                _builder.Append("  berhenti: ").Append(agent.isStopped).Append('\n');
                _builder.Append("Sisa jarak: ").Append(agent.remainingDistance.ToString("F2")).Append('\n');
            }
        }

        var sight = _controller.SightPerception;
        if (sight != null)
        {
            _builder.Append("Melihat pemain: ").Append(sight.CanSeePlayer).Append('\n');
            _builder.Append("Titik terakhir: ").Append(sight.LastSeenPosition.ToString("F1")).Append('\n');
        }

        var target = _controller.Target;
        if (target != null)
        {
            Vector3 offset = target.transform.position - transform.position;
            offset.y = 0f;
            _builder.Append("Pemain sembunyi: ").Append(target.IsHiding);
            _builder.Append("  mati: ").Append(target.IsDead).Append('\n');
            _builder.Append("Jarak ke pemain: ").Append(offset.magnitude.ToString("F2")).Append('\n');
        }

        if (_animator != null)
        {
            AnimatorClipInfo[] clips = _animator.GetCurrentAnimatorClipInfo(0);
            string clipName = clips.Length > 0 ? clips[0].clip.name : "-";
            _builder.Append("Animasi: ").Append(clipName);
            _builder.Append("  rootMotion: ").Append(_animator.applyRootMotion).Append('\n');
        }

        GUI.Label(new Rect(10f, 10f, 900f, 400f), _builder.ToString(), _style);
    }
}
