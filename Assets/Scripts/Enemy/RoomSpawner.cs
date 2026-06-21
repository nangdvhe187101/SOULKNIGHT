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
    public Vector2 roomSize = new Vector2(10f, 6f); // chiều rộng x chiều cao phòng

    private int remainingEnemies;
    private int currentAlive = 0;
    private bool hasSpawned = false;

    public void StartSpawn()
    {
        if (hasSpawned || isCleared) return;
        hasSpawned = true;
        remainingEnemies = totalEnemies;
        StartCoroutine(SpawnLoop());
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
                // Random vị trí trong phòng
                Vector3 randomPos = GetRandomPositionInRoom();
                int index = Random.Range(0, enemyPrefabs.Count);
                SpawnOne(enemyPrefabs[index], randomPos);
                remainingEnemies--;
                yield return new WaitForSeconds(0.2f);
            }

            yield return new WaitForSeconds(0.5f);

            if (remainingEnemies <= 0 && currentAlive <= 0)
            {
                isCleared = true;
                Debug.Log("Phòng đã cleared!");
                yield break;
            }
        }
    }

    Vector3 GetRandomPositionInRoom()
    {
        // Lấy vị trí random trong vùng roomSize, tính từ tâm EnemySpawner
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

    // Hiển thị vùng spawn trong Scene view để dễ chỉnh
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, new Vector3(roomSize.x, roomSize.y, 0));
    }
}