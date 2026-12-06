using System.Collections;
using UnityEngine;

public class Flock : MonoBehaviour
{
    public FlockManager myManager;
    [HideInInspector] public float speed;
    [HideInInspector] public Vector3 direction;

    bool following;

    void Start()
    {
        speed = Random.Range(myManager.minSpeed, myManager.maxSpeed);
        direction = transform.forward * speed;
        StartCoroutine(Flocking());
    }

    void Update()
    {
        if (direction.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(direction),
                myManager.rotationSpeed * Time.deltaTime);
        }

        transform.Translate(0f, 0f, Time.deltaTime * speed);
    }

    IEnumerator Flocking()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(0.3f, 0.5f));
            FlockingRules();
        }
    }

    void FlockingRules()
    {
        Vector3 cohesion = Vector3.zero;
        Vector3 separation = Vector3.zero;
        Vector3 align = Vector3.zero;
        int num = 0;

        foreach (GameObject go in myManager.allFlocks)
        {
            if (go == null || go == gameObject) continue;

            float distance = Vector3.Distance(go.transform.position, transform.position);
            if (distance <= myManager.neighbourDistance)
            {
                cohesion += go.transform.position;
                align += go.GetComponent<Flock>().direction;
                num++;
                if (distance > 0.0001f)
                    separation -= (transform.position - go.transform.position) / (distance * distance);
            }
        }

        Vector3 leaderPull = Vector3.zero;
        float distToLeader = 0f;
        if (myManager.lider != null)
        {
            Vector3 toLeader = myManager.lider.position - transform.position;
            distToLeader = toLeader.magnitude;

            if (!following && distToLeader > myManager.followDistance)
                following = true;
            else if (following && distToLeader < myManager.followDistance * 0.5f)
                following = false;

            if (following && distToLeader > 0.0001f)
                leaderPull = toLeader.normalized * myManager.VelocidadLider;
        }
        else
        {
            following = false;
        }

        if (following)
        {
            if (distToLeader > myManager.followDistance)
                speed = myManager.VelocidadLider * myManager.catchUpMultiplier;
            else
                speed = myManager.VelocidadLider;
        }
        else if (num > 0)
            speed = Mathf.Clamp(align.magnitude, myManager.minSpeed, myManager.maxSpeed);
        else
            speed = Mathf.Clamp(speed, myManager.minSpeed, myManager.maxSpeed);

        if (num > 0)
        {
            align /= num;
            cohesion = (cohesion / num - transform.position).normalized * speed;

            direction = (
                myManager.weightCohesion * cohesion +
                myManager.weightAlign * align +
                myManager.weightSeparation * separation +
                myManager.weightLeader * leaderPull
            ).normalized * speed;
        }
        else if (leaderPull.sqrMagnitude > 0f)
        {
            direction = leaderPull.normalized * speed;
        }

        Transform center = myManager.transform;
        if (myManager.lider != null && !myManager.LiderEnCasa)
            center = myManager.lider;

        Vector3 toCenter = center.position - transform.position;
        float dist = toCenter.magnitude;
        if (dist > myManager.swarmRadius && dist > 0.0001f)
            direction = (direction + toCenter.normalized * speed).normalized * speed;
    }
}
