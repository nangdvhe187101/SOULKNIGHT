using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    public RoomSpawner spawner;

    private bool triggered;

    void OnTriggerEnter2D(Collider2D other)
    {
        TryStartRoom(other);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        TryStartRoom(other);
    }

    void TryStartRoom(Collider2D other)
    {
        if (triggered || spawner == null) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;
        Debug.Log($"{gameObject.name} triggered {spawner.name}");
        spawner.StartSpawn();
    }
}
