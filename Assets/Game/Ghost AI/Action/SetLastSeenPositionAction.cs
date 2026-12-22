using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetLastSeenPosition", story: "Set [LastSeenPosition] from [AI]", category: "Action", id: "5852fd9ee9423e7f16f59bc5d02771ba")]
public partial class SetLastSeenPositionAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector3> LastSeenPosition;
    [SerializeReference] public BlackboardVariable<GhostAIController> AI;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (AI.Value == null && AI.Value.SightPerception == null)
        {
            return Status.Failure;
        }

        LastSeenPosition.Value = AI.Value.SightPerception.LastSeenPosition;
        
        return Status.Success;

    }

    protected override void OnEnd()
    {
    }
}

