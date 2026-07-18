using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Map3TilemapGenerator : MonoBehaviour
{
    [Header("Tilemaps")]
    public Tilemap floorTilemap;
    public Tilemap wallTilemap;
    
    [Header("Tiles")]
    public List<TileBase> floorTiles;
    public TileBase wallTile;

    [Header("Map Settings")]
    public int mapWidth = 100;
    public int mapHeight = 100;
    public int numRooms = 6; // Giảm số phòng để map thoáng hơn
    public int minRoomSize = 12; // Phòng to hơn cho dễ nhìn
    public int maxRoomSize = 18;
    public int corridorWidth = 5; // Hành lang rộng rãi để dễ đi

    [Header("Prefabs")]
    public List<GameObject> enemyPrefabs;
    public GameObject bossPrefab;
    public GameObject doorPrefab;

    public void GenerateDungeon()
    {
        if (floorTilemap == null || wallTilemap == null || floorTiles.Count == 0 || wallTile == null)
        {
            Debug.LogError("Chưa gán đủ Tilemap hoặc Tile cho Generator!");
            return;
        }

        // Làm tối màu tường để phân biệt rõ với nền nhà
        wallTilemap.color = new Color(0.6f, 0.6f, 0.6f, 1f);

        int[,] map = new int[mapWidth, mapHeight];
        List<RectInt> rooms = new List<RectInt>();

        int attempts = 0;
        while (rooms.Count < numRooms && attempts < 100)
        {
            attempts++;
            int rw = Random.Range(minRoomSize, maxRoomSize);
            int rh = Random.Range(minRoomSize, maxRoomSize);
            int rx = Random.Range(5, mapWidth - rw - 5);
            int ry = Random.Range(5, mapHeight - rh - 5);

            RectInt newRoom = new RectInt(rx, ry, rw, rh);
            bool overlap = false;

            foreach (var r in rooms)
            {
                RectInt padded = new RectInt(r.x - 3, r.y - 3, r.width + 6, r.height + 6);
                if (padded.Overlaps(newRoom))
                {
                    overlap = true;
                    break;
                }
            }

            if (!overlap)
            {
                rooms.Add(newRoom);
                for (int x = rx; x < rx + rw; x++)
                {
                    for (int y = ry; y < ry + rh; y++)
                    {
                        map[x, y] = 1;
                    }
                }
            }
        }

        for (int i = 0; i < rooms.Count - 1; i++)
        {
            Vector2Int center1 = new Vector2Int(rooms[i].x + rooms[i].width / 2, rooms[i].y + rooms[i].height / 2);
            Vector2Int center2 = new Vector2Int(rooms[i + 1].x + rooms[i + 1].width / 2, rooms[i + 1].y + rooms[i + 1].height / 2);

            int xDir = (int)Mathf.Sign(center2.x - center1.x);
            for (int x = center1.x; x != center2.x; x += xDir)
            {
                for (int w = -corridorWidth / 2; w <= corridorWidth / 2; w++)
                {
                    if (map[x, center1.y + w] == 0) map[x, center1.y + w] = 3;
                }
            }

            int yDir = (int)Mathf.Sign(center2.y - center1.y);
            for (int y = center1.y; y != center2.y; y += yDir)
            {
                for (int w = -corridorWidth / 2; w <= corridorWidth / 2; w++)
                {
                    if (map[center2.x + w, y] == 0) map[center2.x + w, y] = 3;
                }
            }
        }

        for (int x = 1; x < mapWidth - 1; x++)
        {
            for (int y = 1; y < mapHeight - 1; y++)
            {
                if (map[x, y] == 0)
                {
                    bool nearFloor = false;
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            if (map[x + dx, y + dy] == 1 || map[x + dx, y + dy] == 3) nearFloor = true;
                        }
                    }
                    if (nearFloor) map[x, y] = 2;
                }
            }
        }

        floorTilemap.ClearAllTiles();
        wallTilemap.ClearAllTiles();

        for (int x = 0; x < mapWidth; x++)
        {
            for (int y = 0; y < mapHeight; y++)
            {
                Vector3Int pos = new Vector3Int(x - mapWidth / 2, y - mapHeight / 2, 0);
                if (map[x, y] == 1 || map[x, y] == 3)
                {
                    // FIX: Chỉ dùng gạch Floor 1 (phần tử đầu tiên) để map sáng sủa, không bị lốm đốm hố đen
                    floorTilemap.SetTile(pos, floorTiles[0]);
                }
                else if (map[x, y] == 2)
                {
                    wallTilemap.SetTile(pos, wallTile);
                }
            }
        }

        GameObject[] oldObjs = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        foreach(var obj in oldObjs) {
            if (obj.name.StartsWith("RoomSpawner_") || obj.name.StartsWith("AutoDoor_")) DestroyImmediate(obj);
        }

        for (int i = 0; i < rooms.Count; i++)
        {
            RectInt r = rooms[i];
            Vector3 worldPos = floorTilemap.CellToWorld(new Vector3Int(r.x + r.width / 2 - mapWidth / 2, r.y + r.height / 2 - mapHeight / 2, 0));
            worldPos += new Vector3(floorTilemap.cellSize.x / 2f, floorTilemap.cellSize.y / 2f, 0);

            GameObject spawnerObj = new GameObject($"RoomSpawner_{i}");
            spawnerObj.transform.position = worldPos;
            
            RoomSpawner spawner = spawnerObj.AddComponent<RoomSpawner>();
            RoomTrigger trigger = spawnerObj.AddComponent<RoomTrigger>();
            BoxCollider2D col = spawnerObj.AddComponent<BoxCollider2D>();
            
            col.isTrigger = true;
            col.size = new Vector2(r.width - 2, r.height - 2);
            trigger.spawner = spawner;

            spawner.enemyPrefabs = enemyPrefabs;
            spawner.totalEnemies = 10;
            spawner.maxAlive = 4;
            spawner.roomSize = new Vector2(r.width - 2, r.height - 2);
            spawner.doors = new List<Door>();

            if (doorPrefab != null)
            {
                void CheckAndPlaceDoor(int dx, int dy)
                {
                    if (map[dx, dy] == 3) 
                    {
                        Vector3 doorPos = floorTilemap.CellToWorld(new Vector3Int(dx - mapWidth / 2, dy - mapHeight / 2, 0));
                        doorPos += new Vector3(floorTilemap.cellSize.x / 2f, floorTilemap.cellSize.y / 2f, 0);
                        GameObject doorObj = Instantiate(doorPrefab, doorPos, Quaternion.identity);
                        doorObj.name = $"AutoDoor_{i}_{dx}_{dy}";
                        spawner.doors.Add(doorObj.GetComponent<Door>());
                    }
                }

                for (int y = r.y; y < r.y + r.height; y++) CheckAndPlaceDoor(r.x - 1, y);
                for (int y = r.y; y < r.y + r.height; y++) CheckAndPlaceDoor(r.x + r.width, y);
                for (int x = r.x; x < r.x + r.width; x++) CheckAndPlaceDoor(x, r.y - 1);
                for (int x = r.x; x < r.x + r.width; x++) CheckAndPlaceDoor(x, r.y + r.height);
            }

            if (i == 0)
            {
                spawner.totalEnemies = 0;
                GameObject pSpawn = GameObject.Find("PlayerSpawnPoint");
                if (pSpawn != null) pSpawn.transform.position = worldPos;
            }
            else if (i == rooms.Count - 1)
            {
                spawner.isBossRoom = true;
                spawner.totalEnemies = 1;
                spawner.maxAlive = 1;
                spawner.bossPrefab = bossPrefab;
            }
        }
    }
}
