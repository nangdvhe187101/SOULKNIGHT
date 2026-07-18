using UnityEngine;

[System.Serializable]
public class Wave
{
    public WaveInfo[] enemies;
    public float delayForNextWave = 1.6f;
}

[System.Serializable]
public class WaveInfo
{
    public GameObject enemyPrefab;
    public int amount;
}
