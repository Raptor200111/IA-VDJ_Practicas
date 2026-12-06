using UnityEngine;
using UnityEngine.Serialization;

public class FlockManager : MonoBehaviour
{
    public GameObject flockPrefab;
    public int numFlocks = 20;
    public GameObject[] allFlocks;

    [Header("Área del enjambre")]
    [Range(0.5f, 20f)]
    public float swarmRadius = 2.2f;

    [Range(0.1f, 20f)]
    public float spawnRadius = 1.1f;

    [Range(0.5f, 10f)]
    public float followDistance = 1.2f;

    [Range(1f, 2f)]
    public float catchUpMultiplier = 1.3f;

    [Header("Flocking Settings")]
    [Range(0f, 5f)] public float minSpeed = 0.8f;
    [Range(0f, 5f)] public float maxSpeed = 2.0f;
    [Range(1f, 10f)] public float neighbourDistance = 2.5f;
    [Range(0f, 5f)] public float rotationSpeed = 2.0f;

    [Header("Pesos de las reglas")]
    [Range(0f, 3f)] public float weightCohesion = 1.0f;
    [Range(0f, 3f)] public float weightAlign = 1.0f;
    [Range(0f, 3f)] public float weightSeparation = 1.5f;
    [Range(0f, 3f)] public float weightLeader = 1.8f;

    [Header("Actividad 3")]
    [FormerlySerializedAs("flockLeader")]
    public Transform lider;

    LeaderSpeed cachedLeaderSpeed;

    public float VelocidadLider
    {
        get
        {
            if (lider == null) return maxSpeed;
            if (cachedLeaderSpeed == null || cachedLeaderSpeed.transform != lider)
                cachedLeaderSpeed = lider.GetComponent<LeaderSpeed>();
            return cachedLeaderSpeed != null ? cachedLeaderSpeed.speed : maxSpeed;
        }
    }

    public bool LiderEnCasa
    {
        get
        {
            if (lider == null) return true;
            return Vector3.Distance(lider.position, transform.position) <= swarmRadius;
        }
    }

    void Start()
    {
        float radius = Mathf.Min(spawnRadius, swarmRadius);
        allFlocks = new GameObject[numFlocks];

        for (int i = 0; i < numFlocks; ++i)
        {
            Vector3 onSphere = PointOnSphereEvenly(i, numFlocks);
            Vector3 pos = transform.position + onSphere * radius;

            Vector3 tangent = Vector3.Cross(onSphere, Vector3.up);
            if (tangent.sqrMagnitude < 0.001f)
                tangent = Vector3.Cross(onSphere, Vector3.right);
            tangent.Normalize();

            allFlocks[i] = Instantiate(flockPrefab, pos, Quaternion.LookRotation(tangent));
            allFlocks[i].GetComponent<Flock>().myManager = this;
        }
    }

    static Vector3 PointOnSphereEvenly(int index, int total)
    {
        if (total <= 1)
            return Vector3.forward;

        float offset = 2f / total;
        float increment = Mathf.PI * (3f - Mathf.Sqrt(5f));

        float y = ((index * offset) - 1f) + (offset / 2f);
        float r = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y));
        float phi = index * increment;

        return new Vector3(Mathf.Cos(phi) * r, y, Mathf.Sin(phi) * r).normalized;
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Transform center = transform;
        if (Application.isPlaying && lider != null && !LiderEnCasa)
            center = lider;

        Gizmos.color = new Color(1f, 0.85f, 0.1f, 0.35f);
        Gizmos.DrawWireSphere(center.position, swarmRadius);
        Gizmos.color = new Color(0.2f, 0.9f, 1f, 0.5f);
        Gizmos.DrawWireSphere(transform.position, Mathf.Min(spawnRadius, swarmRadius));
    }
#endif
}
