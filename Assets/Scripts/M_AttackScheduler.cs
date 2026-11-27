using System.Collections.Generic;
using UnityEngine;

public class M_AttackScheduler : Singleton<M_AttackScheduler>
{
    [Header("Attack Scheduler")]
    [SerializeField] private int listCapacity = 1;
    [SerializeField] private float defSlotStayDuration = 0.4f;

    private struct ActiveSlot
    {
        public int requesterID;
        public float timestamp;
        public float duration;

        public ActiveSlot(int requesterID, float timestamp, float duration)
        {
            this.requesterID = requesterID;
            this.timestamp = timestamp;
            this.duration = duration;
        }
    }

    private struct QueuedRequest
    {
        public int requesterID;
        public float duration;

        public QueuedRequest(int requesterID, float duration)
        {
            this.requesterID = requesterID;
            this.duration = duration;
        }
    }

    private readonly List<ActiveSlot> activeSlots = new();
    private readonly Queue<QueuedRequest> waitingQueue = new();

    // Cache so a requester cannot enter the queue multiple times.
    private readonly HashSet<int> cachedRequesters = new();

    public int ActiveCount => activeSlots.Count;
    public int QueueCount => waitingQueue.Count;

    /// <summary>
    /// Returns true if requester was granted an attack slot immediately.
    /// Returns false if requester was queued.
    /// Duplicate requests are ignored.
    /// </summary>
    public bool RequestAttack(int requesterID, float duration = -1f)
    {
        UpdateScheduler();

        if (cachedRequesters.Contains(requesterID))
            return false;

        duration = duration > 0f ? duration : defSlotStayDuration;

        cachedRequesters.Add(requesterID);

        if (activeSlots.Count < listCapacity)
        {
            activeSlots.Add(new ActiveSlot(
                requesterID,
                Time.time,
                duration));

            return true;
        }

        waitingQueue.Enqueue(new QueuedRequest(
            requesterID,
            duration));

        return false;
    }

    /// <summary>
    /// Check whether this requester currently owns an attack slot.
    /// </summary>
    public bool HasAttackSlot(int requesterID)
    {
        UpdateScheduler();

        for (int i = 0; i < activeSlots.Count; i++)
        {
            if (activeSlots[i].requesterID == requesterID)
                return true;
        }

        return false;
    }

    private void UpdateScheduler()
    {
        bool removedSlot = false;

        for (int i = activeSlots.Count - 1; i >= 0; i--)
        {
            ActiveSlot slot = activeSlots[i];

            if (slot.timestamp + slot.duration <= Time.time)
            {
                activeSlots.RemoveAt(i);
                cachedRequesters.Remove(slot.requesterID);
                removedSlot = true;
            }
        }

        if (!removedSlot)
            return;

        PromoteQueuedAttackers();
    }

    private void PromoteQueuedAttackers()
    {
        while (activeSlots.Count < listCapacity &&
               waitingQueue.Count > 0)
        {
            QueuedRequest request = waitingQueue.Dequeue();

            activeSlots.Add(new ActiveSlot(
                request.requesterID,
                Time.time,
                request.duration));
        }
    }

    public void CancelRequest(int requesterID)
    {
        cachedRequesters.Remove(requesterID);

        for (int i = activeSlots.Count - 1; i >= 0; i--)
        {
            if (activeSlots[i].requesterID == requesterID)
                activeSlots.RemoveAt(i);
        }

        if (waitingQueue.Count > 0)
        {
            Queue<QueuedRequest> rebuiltQueue = new();

            while (waitingQueue.Count > 0)
            {
                QueuedRequest request = waitingQueue.Dequeue();

                if (request.requesterID == requesterID)
                    continue;

                rebuiltQueue.Enqueue(request);
            }

            while (rebuiltQueue.Count > 0)
            {
                waitingQueue.Enqueue(rebuiltQueue.Dequeue());
            }
        }

        PromoteQueuedAttackers();
    }
}