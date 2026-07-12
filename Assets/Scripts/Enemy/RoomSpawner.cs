using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomSpawner : MonoBehaviour
{
    [Header("Cấu hình phòng")]
    public bool isBossRoom = false;
    public bool isCleared = false;

    [Header("Quái trong phòng này")]
    public List<GameObject> enemyPrefabs;
    public GameObject bossPrefab;

    [Header("Số lượng")]
    public int totalEnemies = 30;
    public int maxAlive = 15;

    [Header("Vùng spawn random trong phòng")]
    public Vector2 roomSize = new Vector2(10f, 6f);

    [Header("Cửa ra vào")]
    public List<Door> doors;

    [Header("Thời gian delay khóa cửa")]
    public float lockDelay = 1f;

    private int remainingEnemies;
    private int currentAlive = 0;
    private bool hasSpawned = false;

    public void StartSpawn()
    {
        if (hasSpawned || isCleared) return;
        hasSpawned = true;
        remainingEnemies = totalEnemies;

        // Nếu phòng không có quái (ví dụ phòng Start), lập tức báo Clear để mở cửa!
        if (totalEnemies <= 0 && !isBossRoom)
        {
            OnRoomCleared();
            return;
        }

        StartCoroutine(LockDelay());
        StartCoroutine(SpawnLoop());
    }

    IEnumerator LockDelay()
    {
        yield return new WaitForSeconds(lockDelay);
        foreach (var door in doors)
            door?.LockDoor();
    }

    IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(0.3f);

        if (isBossRoom && bossPrefab != null)
        {
            SpawnOne(bossPrefab, transform.position);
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
        var enemy = Instantiate(prefab, position, Quaternion.identity);
        currentAlive++;

        var baseScript = enemy.GetComponent<EnemyBase>();
        if (baseScript != null)
            baseScript.OnDiedCallback = () => OnEnemyDied();
    }

    void OnEnemyDied()
    {
        currentAlive--;
    }

    void OnRoomCleared()
    {
        isCleared = true;
        Debug.Log($"{gameObject.name} cleared! Mở cửa!");
        foreach (var door in doors)
            door?.UnlockDoor();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, new Vector3(roomSize.x, roomSize.y, 0));
    }
}