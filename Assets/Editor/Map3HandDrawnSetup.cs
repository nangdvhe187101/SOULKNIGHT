using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class Map3HandDrawnSetup : EditorWindow
{
    [MenuItem("SoulKnight/Công Cụ Map Vẽ Tay")]
    public static void ShowWindow()
    {
        GetWindow<Map3HandDrawnSetup>("Map Vẽ Tay");
    }

    void OnGUI()
    {
        GUILayout.Label("BƯỚC 1: VẼ MAP", EditorStyles.boldLabel);
        GUILayout.Label("Bạn tự dùng Tilemap Palette để xếp Gạch và Tường theo ý thích.");

        EditorGUILayout.Space();
        GUILayout.Label("BƯỚC 2: ĐẶT VỊ TRÍ PHÒNG & CỬA", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Tạo Vùng Đánh Quái (RoomArea)"))
        {
            GameObject room = new GameObject("RoomArea");
            BoxCollider2D col = room.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(10, 10);
            
            // Cố gắng đặt ở giữa màn hình Scene
            SceneView view = SceneView.lastActiveSceneView;
            if (view != null) room.transform.position = new Vector3(view.pivot.x, view.pivot.y, 0);

            Selection.activeGameObject = room;
            Debug.Log("Hãy kéo BoxCollider2D cho vừa với kích thước phòng của bạn!");
        }

        if (GUILayout.Button("Tạo Cửa Đá (AutoDoor)"))
        {
            GameObject doorPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Rooms/AutoDoor.prefab");
            if (doorPrefab != null)
            {
                GameObject door = (GameObject)PrefabUtility.InstantiatePrefab(doorPrefab);
                
                SceneView view = SceneView.lastActiveSceneView;
                if (view != null) door.transform.position = new Vector3(view.pivot.x, view.pivot.y, 0);
                
                Selection.activeGameObject = door;
            }
            else
            {
                Debug.LogError("Không tìm thấy AutoDoor.prefab. Hãy chạy Tool sinh map 1 lần để nó tạo ra Prefab cửa trước.");
            }
        }

        EditorGUILayout.Space();
        GUILayout.Label("BƯỚC 3: KÍCH HOẠT LOGIC", EditorStyles.boldLabel);
        if (GUILayout.Button("PHÙ PHÉP MAP (Auto-Setup)", GUILayout.Height(40)))
        {
            DoAutoSetup();
        }
    }

    static void DoAutoSetup()
    {
        // 1. Tạo Manager
        GameObject managerObj = GameObject.Find("Map3Manager");
        if (managerObj == null) managerObj = new GameObject("Map3Manager");
        
        Map3LevelManager levelManager = managerObj.GetComponent<Map3LevelManager>();
        if (levelManager == null) levelManager = managerObj.AddComponent<Map3LevelManager>();

        if (levelManager.selectedPlayerPrefab == null)
        {
            GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Player.prefab");
            if (playerPrefab == null) playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/QuanPlayer.prefab");
            levelManager.selectedPlayerPrefab = playerPrefab;
        }

        GameObject pSpawn = GameObject.Find("PlayerSpawnPoint");
        if (pSpawn == null) pSpawn = new GameObject("PlayerSpawnPoint");
        levelManager.playerSpawnPoint = pSpawn.transform;

        // Load Quái
        GameObject skeleton = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Skeleton.prefab");
        GameObject bat = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Bat.prefab");
        GameObject boss = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Boss1.prefab");

        List<GameObject> enemies = new List<GameObject>();
        if (skeleton != null) enemies.Add(skeleton);
        if (bat != null) enemies.Add(bat);

        // 2. Tìm tất cả RoomArea
        GameObject[] allObjects = GameObject.FindObjectsByType<GameObject>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        List<GameObject> roomAreas = new List<GameObject>();
        foreach (var obj in allObjects)
        {
            if (obj.name.Contains("RoomArea")) roomAreas.Add(obj);
        }

        // Tìm tất cả Door
        Door[] allDoors = GameObject.FindObjectsByType<Door>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);

        // Tìm phòng Boss và phòng Xuất Phát
        GameObject bossRoom = null;
        GameObject startRoom = null;
        foreach (var r in roomAreas)
        {
            if (r.name.ToUpper().Contains("BOSS") || (r.transform.parent != null && r.transform.parent.name == "Room4"))
                bossRoom = r;
            
            if (r.name.ToUpper().Contains("START") || (r.transform.parent != null && r.transform.parent.name == "Room11"))
                startRoom = r;
        }

        if (bossRoom == null && roomAreas.Count > 0)
        {
            bossRoom = roomAreas[roomAreas.Count - 1]; 
        }

        if (startRoom == null && roomAreas.Count > 0)
        {
            float minY = 9999f;
            foreach (var r in roomAreas)
            {
                if (r != bossRoom && r.transform.position.y < minY)
                {
                    minY = r.transform.position.y;
                    startRoom = r;
                }
            }
        }

        for (int i = 0; i < roomAreas.Count; i++)
        {
            GameObject room = roomAreas[i];
            
            RoomSpawner spawner = room.GetComponent<RoomSpawner>();
            if (spawner == null) spawner = room.AddComponent<RoomSpawner>();
            
            RoomTrigger trigger = room.GetComponent<RoomTrigger>();
            if (trigger == null) trigger = room.AddComponent<RoomTrigger>();
            trigger.spawner = spawner;

            BoxCollider2D col = room.GetComponent<BoxCollider2D>();
            if (col == null)
            {
                col = room.AddComponent<BoxCollider2D>();
                col.isTrigger = true;
            }

            spawner.enemyPrefabs = enemies;
            spawner.totalEnemies = 10;
            spawner.maxAlive = 4;
            
            // Chỉ tự động chỉnh lại Vùng sinh quái nếu người dùng chưa tự chỉnh bằng tay (khung vàng)
            if (spawner.roomSize == new Vector2(10f, 6f) || spawner.roomSize == Vector2.zero)
            {
                spawner.roomSize = new Vector2(col.size.x - 2, col.size.y - 2);
            }

            spawner.doors = new List<Door>();

            // Tự động gom Cửa vào phòng nếu Cửa nằm lân cận phòng (mở rộng vùng quét thêm 3 ô)
            Bounds expandedBounds = col.bounds;
            expandedBounds.Expand(3f);

            foreach (var door in allDoors)
            {
                if (expandedBounds.Contains(door.transform.position))
                {
                    if (!spawner.doors.Contains(door)) spawner.doors.Add(door);
                }
            }

            // Xử lý Phòng Boss
            if (room == bossRoom)
            {
                spawner.isBossRoom = true;
                spawner.totalEnemies = 1;
                spawner.maxAlive = 1;
                spawner.bossPrefab = boss;
                room.name = "RoomArea_BOSS";
            }
            else
            {
                spawner.isBossRoom = false;
                if (room.name == "RoomArea_BOSS") room.name = "RoomArea";
            }

            // Xử lý Phòng Xuất Phát
            if (room == startRoom)
            {
                spawner.totalEnemies = 0;
                spawner.maxAlive = 0;
                room.name = "RoomArea_START";
                if (pSpawn != null) pSpawn.transform.position = room.transform.position;
            }
        }

        // 3. Xử lý Camera
        Camera mainCam = Camera.main;
        if (mainCam != null && mainCam.GetComponent<Map3CameraFollow>() == null)
        {
            mainCam.gameObject.AddComponent<Map3CameraFollow>();
        }

        EditorUtility.SetDirty(managerObj);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        
        EditorUtility.DisplayDialog("Thông báo", "Đã cập nhật dữ liệu Map thành công!", "OK");
    }
}
