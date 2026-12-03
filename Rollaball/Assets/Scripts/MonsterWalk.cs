using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public sealed class MonsterWalk : MonoBehaviour
{
    [SerializeField] private Transform leftLeg;
    [SerializeField] private Transform rightLeg;

    private NavMeshAgent agent;
    private Quaternion leftRest;
    private Quaternion rightRest;
    private float phase;
    private float weight;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        leftRest = leftLeg.localRotation;
        rightRest = rightLeg.localRotation;
    }

    private void LateUpdate()
    {
        Vector3 velocity = agent.isOnNavMesh ? agent.velocity : Vector3.zero;
        float speed = new Vector2(velocity.x, velocity.z).magnitude;
        float target = speed > .08f ? Mathf.Clamp01(speed / 1.2f) : 0f;
        weight = Mathf.MoveTowards(weight, target, 6f * Time.deltaTime);

        if (target > 0f)
            phase = Mathf.Repeat(phase + speed * Time.deltaTime / .9f, 1f);
        else if (weight == 0f)
            phase = 0f;

        float swing = Mathf.Sin(phase * 2f * Mathf.PI) * 24f * weight;
        leftLeg.localRotation = Quaternion.AngleAxis(swing, Vector3.right) * leftRest;
        rightLeg.localRotation = Quaternion.AngleAxis(-swing, Vector3.right) * rightRest;
    }
}
