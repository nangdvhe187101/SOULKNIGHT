using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSpawner : MonoBehaviour
{
    [Header("Danh sách Prefab nhân vật")]
    public GameObject[] characterPrefabs;

    [Header("Vị trí spawn")]
    public Transform spawnPoint;

    [Header("Camera")]
    public CinemachineCamera cinemachineCamera;

    [Header("UI Stats")]
    public Slider sliderHp;
    public Slider sliderShield;
    public Slider sliderEnergy;

    [Header("UI Text chỉ số")]
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI shieldText;
    public TextMeshProUGUI energyText;

    void Start()
    {
        SpawnSelectedCharacter();
    }

    void SpawnSelectedCharacter()
    {
        int selectedIndex = PlayerPrefs.GetInt("SelectedCharacterIndex", 0);

        if (selectedIndex < 0 || selectedIndex >= characterPrefabs.Length)
            selectedIndex = 0;

        Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : Vector3.zero;
        GameObject player = Instantiate(characterPrefabs[selectedIndex], spawnPos, Quaternion.identity);
        player.name = "Player";

        // Gán camera follow nhân vật vừa spawn
        if (cinemachineCamera != null)
            cinemachineCamera.Follow = player.transform;

        // Gán UI vào PlayerStats
        PlayerStats stats = player.GetComponent<PlayerStats>();
        if (stats != null)
        {
            stats.sliderHp = sliderHp;
            stats.sliderShield = sliderShield;
            stats.sliderEnergy = sliderEnergy;
            stats.hpText = hpText;
            stats.shieldText = shieldText;
            stats.energyText = energyText;
        }

        Debug.Log($"Đã spawn: {PlayerPrefs.GetString("SelectedCharacterName")}");
    }
}