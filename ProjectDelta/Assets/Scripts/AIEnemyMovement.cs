using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class AIEnemyMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    private float waitTimer;

    [SerializeField] private float wanderRadius = 5f;     // Max distance for each short move
    [SerializeField] private float minWaitTime = 1f;      // Shortest pause between moves
    [SerializeField] private float maxWaitTime = 3f;      // Longest pause between moves


    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        Wander();
    }

    void Wander()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                Vector3 randomDirection = Random.insideUnitSphere * wanderRadius; // Generates a random direction within a sphere of radius wanderRadius
                randomDirection += transform.position;
                NavMeshHit hit; // finds a random position on the navmesh within the wander radius
                NavMesh.SamplePosition(randomDirection, out hit, wanderRadius, NavMesh.AllAreas); // Samples a position on the navmesh to avoid obstacles and unreachable areas
                Vector3 finalPosition = hit.position; // Sets the final position to the sampled position on the navmesh
                agent.SetDestination(finalPosition); // Sets the agent's destination to the final position
                waitTimer = Random.Range(minWaitTime, maxWaitTime); // Resets the wait timer to a random value between the minimum and maximum wait times
            }
        }
    }
}
