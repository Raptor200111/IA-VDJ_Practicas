using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Fly Toward Target", story: "[Self] flies toward [Target] at [Speed] until within [StopDistance]", category: "Action", id: "7f8791ed560a69cbb0200f75b4f844c2")]
public partial class FlyTowardTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> Speed;
    [SerializeReference] public BlackboardVariable<float> StopDistance;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Self.Value == null || Target.Value == null)
            return Status.Failure;

        Transform self = Self.Value.transform;
        Transform target = Target.Value.transform;

        float moveSpeed = Speed.Value;
        var leaderSpeed = Self.Value.GetComponent<LeaderSpeed>();
        if (leaderSpeed != null)
            moveSpeed = leaderSpeed.speed;

        Vector3 pos = self.position;
        Vector3 goal = target.position;
        if (Vector3.Distance(pos, goal) <= StopDistance.Value)
            return Status.Success;

        self.position = Vector3.MoveTowards(pos, goal, moveSpeed * Time.deltaTime);

        Vector3 dir = goal - pos;
        if (dir.sqrMagnitude > 0.001f)
        {
            self.rotation = Quaternion.Slerp(
                self.rotation,
                Quaternion.LookRotation(dir),
                Time.deltaTime * 5f);
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}
