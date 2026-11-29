using System;
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float startingHealth = 100f;

    [SerializeField] private float respawnDelay = 2f;

    public float CurrentHealth { get; private set; }
    public float MaxHealth => maxHealth;

    public bool IsDead { get; private set; }

    public event Action<float, float> OnHealthChanged;
    public event Action OnDeath;

    private bool godMode = false;

    private void Awake()
    {
        CurrentHealth =
            Mathf.Clamp(
                startingHealth,
                0f,
                maxHealth);
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(
            CurrentHealth,
            MaxHealth);
    }

    public void TakeDamage(DamageInfo damageInfo)
    {
        if (godMode) 
            return;

        if (IsDead)
            return;

        if (CharacterMotor.Instance.IsInvincible && !(damageInfo.DamageType == DamageType.Void || damageInfo.DamageType == DamageType.Lava || damageInfo.DamageType == DamageType.Spike))
            return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - damageInfo.Damage);

        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        Debug.Log($"Player took {damageInfo.Damage} damage");

        if (CurrentHealth <= 0f)
        {
            Death();
        }
    }

    public void Heal(float amount)
    {
        if (IsDead)
            return;

        CurrentHealth =
            Mathf.Min(
                MaxHealth,
                CurrentHealth + amount);

        OnHealthChanged?.Invoke(
            CurrentHealth,
            MaxHealth);
    }

    public void SetHealth(float value)
    {
        if (IsDead)
            return;

        CurrentHealth =
            Mathf.Clamp(
                value,
                0f,
                MaxHealth);

        OnHealthChanged?.Invoke(
            CurrentHealth,
            MaxHealth);

        if (CurrentHealth <= 0f)
        {
            Death();
        }
    }

    private void Death()
    {
        if (IsDead)
            return;

        IsDead = true;

        if (TryGetComponent(out CharacterMotor motor))
            motor.DisableMovement();

        OnDeath?.Invoke();

        StartCoroutine(RespawnRoutine());

        Debug.Log("Player died.");
    }


    private IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(respawnDelay);

        Respawn();

        if (TryGetComponent(out CharacterMotor motor))
        {
            motor.EnableMovement();
        }
    }

    public void Respawn()
    {
        IsDead = false;

        CurrentHealth = MaxHealth;

        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    //public void RespawnCheckpoint()
    //{
    //    if (!M_CheckpointManager.Instance.HasCheckpoint())
    //    {
    //        Debug.LogWarning("No checkpoint available.");
    //        return;
    //    }

    //    Vector3 checkpointPos = M_SpawnManager.Instance.GetSpawnPosition();

    //    CharacterController controller = GetComponent<CharacterController>();

    //    if (controller != null)
    //    {
    //        controller.enabled = false;
    //    }

    //    transform.position = checkpointPos;

    //    if (controller != null)
    //    {
    //        controller.enabled = true;
    //        controller.height = 2;
    //    }

    //    if (TryGetComponent(out CharacterMotor motor))
    //    {
    //        motor.ResetMovementState();
    //    }

    //    Debug.Log($"Respawning to {checkpointPos}");
    //}

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            godMode = !godMode;
            Heal(maxHealth);
        }
    }
}