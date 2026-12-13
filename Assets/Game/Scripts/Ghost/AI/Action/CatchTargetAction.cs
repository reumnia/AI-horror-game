using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Catch Target", story: "[AI] catches target", category: "Action", id: "d9f2fb5c9b3b42748cedb1917711ad26")]
public partial class CatchTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GhostAIController> AI;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (AI.Value == null)
        {
            return Status.Failure;
        }
        AI.Value.CatchTarget();
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}
