using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    public RoomSpawner spawner;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            spawner?.StartSpawn();
        }
    }
}
