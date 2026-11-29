using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Rigidbody))]
public class EnemyLaunchable : MonoBehaviour
{
    [Header("Landing")]
    [SerializeField] private float relandDelay = 0.2f;

    [Header("NavMesh Recovery")]
    [SerializeField] private float navMeshSearchRadius = 10f;
    [SerializeField] private float navMeshReturnSpeed = 5f;
    [SerializeField] private float navMeshArrivalDistance = 0.25f;

    private NavMeshAgent agent;
    private Rigidbody rb;

    private bool launched;
    private bool returningToNavMesh;

    private Vector3 navMeshRecoveryPoint;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = true;
    }

    private void Update()
    {
        if (!returningToNavMesh)
            return;

        Vector3 direction = navMeshRecoveryPoint - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude <= navMeshArrivalDistance * navMeshArrivalDistance)
        {
            FinishRecovery();
            return;
        }

        transform.position += direction.normalized * navMeshReturnSpeed * Time.deltaTime;
    }

    public void Launch(Vector3 direction, float horizontalForce, float verticalForce)
    {
        if (launched)
            return;

        StopAllCoroutines();

        launched = true;
        returningToNavMesh = false;

        if (agent.enabled)
            agent.enabled = false;

        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        direction.y = 0f;
        direction.Normalize();

        rb.AddForce( direction * horizontalForce + Vector3.up * verticalForce, ForceMode.VelocityChange);

        StartCoroutine(CheckForLanding());
    }

    private IEnumerator CheckForLanding()
    {
        yield return new WaitForSeconds(0.25f);

        while (rb.linearVelocity.sqrMagnitude > 1f)
            yield return null;

        yield return new WaitForSeconds(relandDelay);

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        launched = false;

        TryRecoverToNavMesh();
    }

    private void TryRecoverToNavMesh()
    {
        if (NavMesh.SamplePosition( transform.position, out NavMeshHit hit, navMeshSearchRadius,  NavMesh.AllAreas))
        {
            navMeshRecoveryPoint = hit.position;
            returningToNavMesh = true;
        }
    }

    private void FinishRecovery()
    {
        returningToNavMesh = false;

        transform.position = navMeshRecoveryPoint;

        agent.enabled = true;

        if (agent.isOnNavMesh)
        {
            agent.Warp(navMeshRecoveryPoint);
        }
    }
}