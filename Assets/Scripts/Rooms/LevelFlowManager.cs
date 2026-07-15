using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ProgressionStep
{
    [Tooltip("RoomSpawner for this room.")]
    public RoomSpawner room;

    [Tooltip("Optional progression gates. Leave empty for Map2's open-start layout.")]
    public List<Door> gateDoors;
}

public class LevelFlowManager : MonoBehaviour
{
    [Header("Room order")]
    [Tooltip("Order used for logging/progression. Map2 keeps gates open at start.")]
    public List<ProgressionStep> progression;

    [Header("Progression gates")]
    [Tooltip("Off for the redesigned Map2: all gates start open, room doors lock only during combat.")]
    public bool lockProgressionGatesOnStart = false;

    [Header("Fallback room detection")]
    [Tooltip("Starts rooms when the player is inside a room spawner's roomSize box, even if trigger colliders fail.")]
    public bool autoStartRoomsByBounds = true;

    private Transform player;
    private bool warnedMissingPlayer;

    void Start()
    {
        var playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogWarning("LevelFlowManager could not find a GameObject tagged Player at Start.");
        }

        Debug.Log($"LevelFlowManager ready. AutoStartByBounds={autoStartRoomsByBounds}, ProgressionRooms={progression.Count}");

        if (lockProgressionGatesOnStart)
        {
            LockAllProgressionGates();
        }

        RegisterRoomClearEvents();

        if (lockProgressionGatesOnStart && progression.Count > 0)
        {
            OpenGate(progression[0]);
        }
    }

    void Update()
    {
        if (!autoStartRoomsByBounds) return;

        if (player == null)
        {
            var playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject == null)
            {
                if (!warnedMissingPlayer)
                {
                    Debug.LogWarning("LevelFlowManager still cannot find a GameObject tagged Player during Play.");
                    warnedMissingPlayer = true;
                }

                return;
            }

            player = playerObject.transform;
            warnedMissingPlayer = false;
            Debug.Log($"LevelFlowManager found Player during Play at {player.position}.");
        }

        foreach (var step in progression)
        {
            if (step == null || step.room == null) continue;
            step.room.TryStartIfPlayerInside(player.position);
        }
    }

    void LockAllProgressionGates()
    {
        foreach (var step in progression)
        {
            if (step.gateDoors == null) continue;

            foreach (var door in step.gateDoors)
            {
                door?.LockDoor();
            }
        }
    }

    void RegisterRoomClearEvents()
    {
        for (int i = 0; i < progression.Count; i++)
        {
            int nextIndex = i + 1;
            var step = progression[i];

            if (step.room == null) continue;

            step.room.OnRoomClearedEvent += () =>
            {
                Debug.Log($"{step.room.name} cleared in progression.");

                if (lockProgressionGatesOnStart && nextIndex < progression.Count)
                {
                    OpenGate(progression[nextIndex]);
                }
            };
        }
    }

    void OpenGate(ProgressionStep step)
    {
        if (step.gateDoors == null) return;

        foreach (var door in step.gateDoors)
        {
            door?.UnlockDoor();
        }
    }
}
