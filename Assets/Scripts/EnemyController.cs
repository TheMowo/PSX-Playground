using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [Header("Agent Settings")]
    [SerializeField] private float agentSpeed = 8f;
    [SerializeField] private float agentAcceleration = 120f;
    [SerializeField] private float agentAngularSpeed = 720f;
    [SerializeField] private float agentStoppingDistance = 6f;

    [Header("Navigation")]
    [SerializeField] private float pathRefreshRate = 0.15f;
    

    private EnemyBrain brain;
    private EnemyBlackboard blackboard;
    private NavMeshAgent agent;

    private EnemyState currentState;

    private float nextPathUpdate;

    private void Awake()
    {
        brain = GetComponent<EnemyBrain>();
        blackboard = GetComponent<EnemyBlackboard>();
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        SetupAgent();
    }

    private void FixedUpdate()
    {
        switch (currentState)
        {
            case EnemyState.Dormant:
                HandleDormant();
                break;

            case EnemyState.Chase:
                HandleChase();
                break;
        }
    }


    private void SetupAgent()
    {
        agent.speed = agentSpeed;
        agent.acceleration = agentAcceleration;
        agent.angularSpeed = agentAngularSpeed;
        agent.stoppingDistance = agentStoppingDistance;
        agent.autoTraverseOffMeshLink = true;
    }

    private void HandleDormant()
    {
        agent.isStopped = true;
    }

    private void HandleChase()
    {
        if (!agent.enabled)
            return;

        if (!agent.isOnNavMesh)
            return;

        if (blackboard.CurrentTarget == null)
            return;

        if (Time.time >= nextPathUpdate)
        {
            nextPathUpdate = Time.time + pathRefreshRate;

            blackboard.CurrentDestination = blackboard.CurrentTarget.position;

            if (!agent.enabled)
                return;

            if (!agent.isOnNavMesh)
                return;

            agent.SetDestination(blackboard.CurrentDestination);
        }

        agent.isStopped = false;
    }

    private void OnEnable()
    {
        brain.OnStateChanged += HandleStateChanged;
    }

    private void OnDisable()
    {
        brain.OnStateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(EnemyState state)
    {
        currentState = state;
    }
}