using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private Transform player;
    private NavMeshAgent agent;

    private void Awake() => agent = GetComponent<NavMeshAgent>();

    private void Start() => agent.enabled = true;

    private void Update()
    {
        if (!agent.isOnNavMesh)
            return;

        if (player != null)
            agent.SetDestination(player.position);
        else if (agent.hasPath)
            agent.ResetPath();
    }
}

