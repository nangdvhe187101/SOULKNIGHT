using System.Collections.Generic;
using UnityEngine;

public class Map3Generator : MonoBehaviour
{
    [Header("Room Prefabs")]
    public GameObject startRoomPrefab;
    public GameObject[] normalRoomPrefabs;
    public GameObject bossRoomPrefab;

    [Header("Generator Settings")]
    public Vector2 roomOffset = new Vector2(25f, 0f);

    private List<GameObject> spawnedRooms = new List<GameObject>();

    void Start()
    {
        GenerateMap();
    }

    public void GenerateMap()
    {
        // YÊU CẦU: Map 3 là map cuối, chỉ cần đánh quái qua từng phòng. Cuối cùng là Boss.
        int numRooms = 10; 

        // Biến lưu vị trí để đặt phòng tiếp theo. Phòng đầu tiên ở tọa độ (0,0)
        Vector2 currentPosition = Vector2.zero;

        // 1. Tạo Phòng Bắt Đầu (Start Room)
        if (startRoomPrefab != null)
        {
            // Instantiate dùng để tạo ra một bản sao (clone) của Prefab đưa vào Scene
            GameObject startRoom = Instantiate(startRoomPrefab, currentPosition, Quaternion.identity);
            startRoom.name = "Start Room";
            spawnedRooms.Add(startRoom);
            
            // Tịnh tiến vị trí x lên một khoảng roomOffset để phòng tiếp theo không bị đè lên phòng cũ
            currentPosition += roomOffset;
        }

        // 2. Tạo Các Phòng Thường (Normal Rooms)
        // Trừ đi 2 vì đã có 1 Start Room và 1 Boss Room
        for (int i = 0; i < numRooms - 2; i++)
        {
            if (normalRoomPrefabs != null && normalRoomPrefabs.Length > 0)
            {
                // Chọn ngẫu nhiên 1 loại phòng trong mảng normalRoomPrefabs
                int randIndex = Random.Range(0, normalRoomPrefabs.Length);
                GameObject room = Instantiate(normalRoomPrefabs[randIndex], currentPosition, Quaternion.identity);
                room.name = $"Normal Room {i + 1}";
                spawnedRooms.Add(room);
                
                // Tiếp tục tịnh tiến vị trí cho phòng sau
                currentPosition += roomOffset;
            }
        }

        // 3. Spawn Boss Room
        if (bossRoomPrefab != null)
        {
            GameObject bossRoom = Instantiate(bossRoomPrefab, currentPosition, Quaternion.identity);
            bossRoom.name = "Boss Room";
            spawnedRooms.Add(bossRoom);
        }

        Debug.Log($"Map 3 Generated with {numRooms} rooms.");
    }
}
