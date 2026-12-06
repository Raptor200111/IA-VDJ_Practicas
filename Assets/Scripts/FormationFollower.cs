using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class FormationFollower : MonoBehaviour
{
    public Transform leader;
    public Vector3 slotOffset = new Vector3(-1.5f, 0f, -1.5f);
    public bool matchLeaderRotation = true;

    NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (leader == null) return;

        Vector3 slotWorld = leader.position + leader.rotation * slotOffset;
        agent.SetDestination(slotWorld);

        if (matchLeaderRotation && agent.velocity.sqrMagnitude < 0.05f)
        {
            Vector3 fwd = leader.forward;
            fwd.y = 0f;
            if (fwd.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(fwd),
                    Time.deltaTime * 5f);
        }
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (leader == null) return;
        Vector3 slotWorld = leader.position + leader.rotation * slotOffset;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(slotWorld, 0.25f);
        Gizmos.DrawLine(leader.position, slotWorld);
    }
#endif
}
