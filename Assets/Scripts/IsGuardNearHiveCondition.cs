using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(
    name: "IsGuardNearHive",
    story: "[Guard] is closer to [Hive] than [ChaseDistance] (return at [ReturnDistance])",
    category: "Conditions",
    id: "88b69335fb356b9893c42feeee8ac3ba")]
public partial class IsGuardNearHiveCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Guard;
    [SerializeReference] public BlackboardVariable<GameObject> Hive;
    [SerializeReference] public BlackboardVariable<float> ChaseDistance;
    [SerializeReference] public BlackboardVariable<float> ReturnDistance;

    bool isChasing;

    public override bool IsTrue()
    {
        if (Guard?.Value == null || Hive?.Value == null)
            return false;

        float d = Vector3.Distance(
            Guard.Value.transform.position,
            Hive.Value.transform.position);

        float chase = ChaseDistance != null ? ChaseDistance.Value : 6f;
        float ret = ReturnDistance != null ? ReturnDistance.Value : 10f;
        if (ret < chase)
            ret = chase;

        if (!isChasing && d <= chase)
            isChasing = true;
        else if (isChasing && d >= ret)
            isChasing = false;

        return isChasing;
    }

    public override void OnStart() { }
    public override void OnEnd() { }
}
