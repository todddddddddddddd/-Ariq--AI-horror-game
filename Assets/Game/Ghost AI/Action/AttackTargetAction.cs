using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Attack Target", story: "[AI] Attack Target", category: "Action", id: "aa03d79469dad88e89df269915cfd7a9")]
public partial class AttackTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GhostAIController> AI;
    protected override Status OnStart()
    {
        if (AI == null || AI.Value == null) 
        return Status.Failure;
        return AI.Value.Attack() ? Status.Success : Status.Failure;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

