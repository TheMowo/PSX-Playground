using Sirenix.Utilities;
using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    [SerializeField] private List<EnemyHealth> enemies = new();
    [SerializeField] private Core core;
    [SerializeField] private List<Door> doors = new();

    private bool playerInside;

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
            door.SetLocked(true);
        }

        if (!enemies.IsNullOrEmpty())
        {
            foreach (EnemyHealth enemy in enemies)
            {
                enemies.Add(enemy);
                enemy.RegisterRoom(this);
            }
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
        if (other.TryGetComponent<PlayerPublicRef>(out _))
        {
            playerInside = true;

            if (enemies.IsNullOrEmpty())
            {
                RoomCleared();
            }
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

        if (enemies.Count == 0)
            RoomCleared();
    }

    private void RoomCleared()
    {
        Debug.Log("Room Cleared!");

        M_AudioManager.Instance.Play_Room_Clear();

        foreach (Door door in doors)
        {
            door.SetLocked(false);
        }

        if (core != null)
            core.SetLocked(false);
    }

    private void ForceClearRoom()
    {
        // Copy list to avoid modification during iteration.
        List<EnemyHealth> enemiesToRemove = new(enemies);

        foreach (EnemyHealth enemy in enemiesToRemove)
        {
            if (enemy == null)
                continue;

            DamageInfo dmgInfo = new DamageInfo(9999, DamageType.Void, gameObject);
            enemy.TakeDamage(dmgInfo);
        }

        enemies.Clear();

        RoomCleared();
    }
}