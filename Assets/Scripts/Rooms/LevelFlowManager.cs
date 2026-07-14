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

    void Start()
    {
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
