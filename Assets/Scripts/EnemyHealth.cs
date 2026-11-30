using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    private float baseHealth = 50;
    private float currentHealth;
    private float maxHealth;

    [SerializeField] private bool isKillable = true;

    [Header("Assignables")]
    [SerializeField] private DamagePopup popupPrefab;
    [SerializeField] private ParticleSystem bloodParticlePrefab;
    [SerializeField] private Transform headPosition;

    private ParticleSystem bloodParticleInstance;

    private readonly List<Room> registeredRooms = new();

    public void Setup()
    {
        currentHealth = baseHealth;
        maxHealth = baseHealth;
    }

    public void TakeDamage(DamageInfo damageInfo)
    {
        currentHealth -= damageInfo.Damage;

        SpawnHitEffect(damageInfo.Damage);
        SpawnBloodParticles();

        if (damageInfo.DamageType == DamageType.BoomerangOutgoing)
        {
            Debug.Log("Hit by outgoing boomerang");
            M_ScoreManager.Instance.AddScore(ScoreId.BoxThrow);
        }
        else if (damageInfo.DamageType == DamageType.BoomerangReturning)
        {
            Debug.Log("Hit by returning boomerang");
            M_ScoreManager.Instance.AddScore(ScoreId.BoxReturn);
        }
        else if (damageInfo.DamageType == DamageType.Dash)
        {
            Debug.Log("Hit by dash");
            M_ScoreManager.Instance.AddScore(ScoreId.Dash);
        }
        else if (damageInfo.DamageType == DamageType.Lava)
        {
            Debug.Log("Hit by lava");
            M_ScoreManager.Instance.AddScore(ScoreId.Lava);
        }
        else if (damageInfo.DamageType == DamageType.Void)
        {
            Debug.Log("Hit by void");
            M_ScoreManager.Instance.AddScore(ScoreId.Void);
        }

        if (!isKillable)
            return;

        if (currentHealth <= 0f)
            Death();
    }

    private void Death()
    {
        M_ScoreManager.Instance.RegisterKill();

        foreach (Room room in registeredRooms)
        {
            if (room != null)
            {
                room.RemoveEnemy(this);
            }
        }

        registeredRooms.Clear();

        Destroy(gameObject);
    }

    private void SpawnHitEffect(float damage)
    {
        if (popupPrefab == null || headPosition == null)
            return;

        Vector3 spawnPos = headPosition.position;

        if (Camera.main != null)
            spawnPos += Camera.main.transform.forward * 4f;

        DamagePopup popup =
            Instantiate(popupPrefab, spawnPos, Quaternion.identity);

        popup.Initialize(damage);
    }

    private void SpawnBloodParticles()
    {
        if (bloodParticlePrefab == null || headPosition == null)
            return;

        bloodParticleInstance =
            Instantiate(bloodParticlePrefab, headPosition.position, Quaternion.identity);
    }

    public void RegisterRoom(Room room)
    {
        if (room == null)
            return;

        if (!registeredRooms.Contains(room))
        {
            registeredRooms.Add(room);
        }
    }
}