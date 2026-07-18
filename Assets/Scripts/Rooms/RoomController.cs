using System;
using System.Collections;
using UnityEngine;

public class RoomController : MonoBehaviour
{
    public DoorController door;
    public EnemySpawner spawner;
    private bool isFinished = false;

    private void Awake()
    {
        spawner.OnRoomClear += RoomClear;
    }

    public void StartRoom()
    {
        spawner.StartRoom();
    }

    public void RoomClear()
    {
        isFinished = true;
        door.OpenDoor();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && !isFinished)
            StartRoom();
    }
}
