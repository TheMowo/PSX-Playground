using System;
using TMPro;
using UnityEngine;

public enum EnemyState
{
    Dormant,
    Chase,
    Attack,
    Stunned,
    Dead
}

public class EnemyBrain : MonoBehaviour
{
    public event Action<EnemyState> OnStateChanged;

    [SerializeField] private Animator animator;

    [SerializeField] private float attackRange = 3f;
    [SerializeField] private TextMeshProUGUI debugStateText;

    private EnemyBlackboard blackboard;

    private EnemyState currentState;

    public EnemyState CurrentState => currentState;

    private void Awake()
    {
        blackboard = GetComponent<EnemyBlackboard>();

        blackboard.IsAlive = true;
        blackboard.IsAggro = false;
    }

    private void Update()
    {
        EvaluateState();
    }

    private void EvaluateState()
    {
        blackboard.WantsToAttack = false;

        if (!blackboard.IsAlive)
        {
            SetState(EnemyState.Dead);
            animator.SetTrigger("Run");
            return;
        }

        if (!blackboard.IsAggro)
        {
            SetState(EnemyState.Dormant);
            animator.SetTrigger("Idle");
            return;
        }

        if (blackboard.CurrentTarget == null)
        {
            SetState(EnemyState.Dormant);
            animator.SetTrigger("Idle");
            return;
        }

        if (blackboard.IsAttacking)
        {
            SetState(EnemyState.Attack);
            animator.SetTrigger("Attack");
            M_AudioManager.Instance.Play_Enemy_Attack(gameObject);
            return;
        }

        float sqrDistance = (transform.position - blackboard.CurrentTarget.position).sqrMagnitude;

        bool canAttack = sqrDistance <= attackRange * attackRange && !blackboard.AttackOnCooldown;

        if (canAttack && M_AttackScheduler.HasInstance)
        {
            if (!blackboard.AttackRequested)
            {
                blackboard.AttackRequested = true;

                M_AttackScheduler.Instance.RequestAttack(GetInstanceID());
            }

            if (M_AttackScheduler.Instance.HasAttackSlot(GetInstanceID()))
            {
                SetState(EnemyState.Attack);
                return;
            }
        }

        if (!canAttack)
        {
            blackboard.AttackRequested = false;

            M_AttackScheduler.Instance.CancelRequest(GetInstanceID());
        }

        SetState(EnemyState.Chase);
    }

    private void SetState(EnemyState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;

        Debug.Log($"{name} -> {currentState}");

        if (debugStateText != null)
            debugStateText.text = currentState.ToString();

        OnStateChanged?.Invoke(currentState);
    }
}