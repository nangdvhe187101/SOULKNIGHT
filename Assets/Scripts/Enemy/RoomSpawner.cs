using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomSpawner : MonoBehaviour
{
    [Header("Room config")]
    public bool isBossRoom = false;
    public bool isCleared = false;

    [Header("Enemies")]
    public List<GameObject> enemyPrefabs;
    public GameObject bossPrefab;

    [Header("Counts")]
    public int totalEnemies = 30;
    public int maxAlive = 15;

    [Header("Random spawn area")]
    public Vector2 roomSize = new Vector2(10f, 6f);

    [Header("Doors locked during this room's combat")]
    public List<Door> doors;

    [Header("Door lock delay")]
    public float lockDelay = 0.15f;

    public System.Action OnRoomClearedEvent;

    private int remainingEnemies;
    private int currentAlive = 0;
    private bool hasSpawned = false;
    private Transform player;
    private bool warnedMissingPlayer;

    void Start()
    {
        var playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        if (gameObject.name.Contains("Room_03") || gameObject.name.Contains("Room_04"))
        {
            Debug.Log($"{gameObject.name} ready. Pos={transform.position}, Size={roomSize}, Enemies={(enemyPrefabs == null ? 0 : enemyPrefabs.Count)}, Boss={(bossPrefab != null)}");
        }
    }

    void Update()
    {
        if (hasSpawned || isCleared) return;

        if (player == null)
        {
            var playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject == null)
            {
                if (!warnedMissingPlayer && (gameObject.name.Contains("Room_03") || gameObject.name.Contains("Room_04")))
                {
                    Debug.LogWarning($"{gameObject.name} cannot auto-start because no GameObject is tagged Player.");
                    warnedMissingPlayer = true;
                }

                return;
            }

            player = playerObject.transform;
            warnedMissingPlayer = false;
        }

        TryStartIfPlayerInside(player.position);
    }

    public bool TryStartIfPlayerInside(Vector3 playerPosition)
    {
        if (hasSpawned || isCleared) return false;

        Vector3 delta = playerPosition - transform.position;
        bool playerInsideRoom =
            Mathf.Abs(delta.x) <= roomSize.x * 0.5f &&
            Mathf.Abs(delta.y) <= roomSize.y * 0.5f;

        float fallbackRadius = Mathf.Max(roomSize.x, roomSize.y) * 0.75f;
        bool playerNearRoom = delta.sqrMagnitude <= fallbackRadius * fallbackRadius;

        if (playerInsideRoom || playerNearRoom)
        {
            Debug.Log($"{gameObject.name} auto-started. Delta={delta}, Size={roomSize}");
            StartSpawn();
            return true;
        }

        return false;
    }

    public void StartSpawn()
    {
        if (hasSpawned || isCleared) return;

        hasSpawned = true;
        remainingEnemies = totalEnemies;
        StartCoroutine(LockDelay());
        StartCoroutine(SpawnLoop());
    }

    IEnumerator LockDelay()
    {
        yield return new WaitForSeconds(lockDelay);

        foreach (var door in doors)
        {
            door?.LockDoor();
        }
    }

    IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(0.3f);

        if (isBossRoom && bossPrefab != null)
        {
            SpawnOne(bossPrefab, transform.position);
            remainingEnemies = enemyPrefabs != null && enemyPrefabs.Count > 0 ? totalEnemies : 0;
        }

        if ((enemyPrefabs == null || enemyPrefabs.Count == 0) && !isBossRoom)
        {
            Debug.LogWarning($"{gameObject.name} has no enemy prefabs. Marking room cleared.");
            OnRoomCleared();
            yield break;
        }

        while (remainingEnemies > 0 || currentAlive > 0)
        {
            while (remainingEnemies > 0 && currentAlive < maxAlive)
            {
                Vector3 randomPos = GetRandomPositionInRoom();
                int index = Random.Range(0, enemyPrefabs.Count);
                SpawnOne(enemyPrefabs[index], randomPos);
                remainingEnemies--;
                yield return new WaitForSeconds(0.2f);
            }

            yield return new WaitForSeconds(0.5f);

            if (remainingEnemies <= 0 && currentAlive <= 0)
            {
                OnRoomCleared();
                yield break;
            }
        }
    }

    Vector3 GetRandomPositionInRoom()
    {
        float x = Random.Range(-roomSize.x / 2f, roomSize.x / 2f);
        float y = Random.Range(-roomSize.y / 2f, roomSize.y / 2f);
        return transform.position + new Vector3(x, y, 0);
    }

    void SpawnOne(GameObject prefab, Vector3 position)
    {
        if (prefab == null) return;

        var enemy = Instantiate(prefab, position, Quaternion.identity);
        currentAlive++;

        var baseScript = enemy.GetComponent<EnemyBase>();
        if (baseScript != null)
        {
            baseScript.OnDiedCallback = OnEnemyDied;
        }
    }

    void OnEnemyDied()
    {
        currentAlive--;

        if (hasSpawned && remainingEnemies <= 0 && currentAlive <= 0)
        {
            OnRoomCleared();
        }
    }

    void OnRoomCleared()
    {
        if (isCleared) return;

        isCleared = true;
        Debug.Log($"{gameObject.name} cleared. Opening room doors.");

        foreach (var door in doors)
        {
            door?.UnlockDoor();
        }

        OnRoomClearedEvent?.Invoke();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, new Vector3(roomSize.x, roomSize.y, 0));
    }
}
