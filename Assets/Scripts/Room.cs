using Sirenix.Utilities;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Room : MonoBehaviour
{
    [SerializeField] private List<EnemyHealth> enemies = new();
    [SerializeField] private Core core;
    [SerializeField] private List<Door> doors = new();

    private bool playerInside;
    private bool roomCleared;

    public IReadOnlyList<EnemyHealth> Enemies => enemies;

    private void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    private void Start()
    {
        if (core != null)
            core.SetLocked(true);

        foreach (Door door in doors)
        {
            if (door != null)
                door.SetLocked(true);
        }

        // Remove missing references assigned in inspector.
        enemies.RemoveAll(e => e == null);

        foreach (EnemyHealth enemy in enemies)
        {
            enemy.RegisterRoom(this);
        }
    }

    private void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.F2))
        {
            ForceClearRoom();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<PlayerPublicRef>(out _))
            return;

        playerInside = true;

        CleanupEnemyList();

        if (enemies.Count == 0)
        {
            RoomCleared();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<PlayerPublicRef>(out _))
        {
            playerInside = false;
        }
    }

    public void RemoveEnemy(EnemyHealth enemy)
    {
        enemies.Remove(enemy);

        CleanupEnemyList();

        Debug.Log($"Enemies remaining: {enemies.Count}");

        if (enemies.Count == 0)
        {
            RoomCleared();
        }
    }

    private void CleanupEnemyList()
    {
        enemies.RemoveAll(e => e == null);
    }

    private void RoomCleared()
    {
        if (roomCleared)
            return;

        roomCleared = true;

        Debug.Log("Room Cleared!");

        M_AudioManager.Instance.Play_Room_Clear();

        foreach (Door door in doors)
        {
            if (door != null)
                door.SetLocked(false);
        }

        if (core != null)
            core.SetLocked(false);
    }

    private void ForceClearRoom()
    {
        List<EnemyHealth> enemiesToKill = new(enemies);

        foreach (EnemyHealth enemy in enemiesToKill)
        {
            if (enemy == null)
                continue;

            DamageInfo dmgInfo =
                new DamageInfo(9999, DamageType.Void, gameObject);

            enemy.TakeDamage(dmgInfo);
        }

        CleanupEnemyList();

        if (enemies.Count == 0)
        {
            RoomCleared();
        }
    }
}