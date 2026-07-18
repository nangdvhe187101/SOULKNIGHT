using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemySpawner : MonoBehaviour
{
    public bool isClear;
    public Wave[] waves;
    public Transform[] spawnPoints;
    public DoorController door;
    public PolygonCollider2D spawnArea;
    private int currentWave;
    private int aliveEnemies = 0;
    private bool isStarted;
    public event Action OnRoomClear;

    public void StartRoom()
    {
        if (isStarted || isClear) return;
        isStarted = true;
        door.isClosed = true;
        StartCoroutine(StartRoomRoutine());
    }

    private IEnumerator StartRoomRoutine()
    {
        door.CloseDoor();
        yield return new WaitForSeconds(2f);
        SpawnWave();
    }

    private void SpawnWave()
    {
        Wave wave = waves[currentWave];
        foreach (WaveInfo wi in wave.enemies)
        {
            for (int i = 0; i < wi.amount; i++)
                SpawnEnemy(wi.enemyPrefab);
        }
    }

    private void SpawnEnemy(GameObject prefab)
    {
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];

        GameObject enemy = Instantiate(prefab, point.position, Quaternion.identity);

        EnemyBase eb = enemy.GetComponent<EnemyBase>();

        if (eb != null)
        {
            aliveEnemies++;
            eb.OnDiedCallback += OnEnemyDied;
        }
    }

    private void OnEnemyDied()
    {
        aliveEnemies--;
        if (aliveEnemies <= 0)
        {
            StartCoroutine(NextWave());
        }
    }

    private IEnumerator NextWave()
    {
        yield return new WaitForSeconds(waves[currentWave].delayForNextWave);

        currentWave++;

        if (currentWave >= waves.Length)
        {
            RoomClear();
        }
        else
        {
            SpawnWave();
        }
    }

    private void RoomClear()
    {
        isClear = true;
        OnRoomClear?.Invoke();
    }
}