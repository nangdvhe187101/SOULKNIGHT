using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Map2PreparationTool
{
    private const string ToolRootName = "Map2_Setup";

    [MenuItem("Tools/SOULKNIGHT/Prepare Map2 Scene")]
    public static void PrepareMap2Scene()
    {
        var scene = SceneManager.GetActiveScene();
        if (!scene.name.Contains("Map2"))
        {
            if (!EditorUtility.DisplayDialog(
                    "Prepare Map2 Scene",
                    $"Scene dang mo la '{scene.name}', khong phai Map2. Van tiep tuc?",
                    "Tiep tuc",
                    "Huy"))
            {
                return;
            }
        }

        var parent = FindObjectByName("Level 1") ?? FindObjectByName("Level 2");
        var root = EnsureChild(parent, ToolRootName);
        var spawnerGroup = EnsureChild(root.transform, "Spawners");
        var triggerGroup = EnsureChild(root.transform, "Triggers");
        var doorGroup = EnsureChild(root.transform, "Doors");
        EnsureChild(root.transform, "Manual_Placement_Guides");

        OrganizeSpawners(spawnerGroup.transform);
        OrganizeTriggers(triggerGroup.transform);
        OrganizeDoors(doorGroup.transform);
        EnsureLayoutGuides();
        CleanupLevelFlowManager();

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Map2PreparationTool: Da tao nhom Map2_Setup, gom spawner/trigger/door va xoa reference rong trong LevelFlowManager. Hay save scene bang Ctrl+S.");
    }

    [MenuItem("Tools/SOULKNIGHT/Select Map2 Floor Tilemap")]
    public static void SelectFloorTilemap()
    {
        SelectObjectByName("Tilemap_Floor");
    }

    [MenuItem("Tools/SOULKNIGHT/Select Map2 Wall Tilemap")]
    public static void SelectWallTilemap()
    {
        SelectObjectByName("Tilemap_wall");
    }

    [MenuItem("Tools/SOULKNIGHT/Create Map2 Layout Guides")]
    public static void CreateMap2LayoutGuides()
    {
        EnsureLayoutGuides();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Map2PreparationTool: Da tao/cap nhat cac khung guide cho layout Map2.");
    }

    [MenuItem("Tools/SOULKNIGHT/Configure Redesigned Map2")]
    public static void ConfigureRedesignedMap2()
    {
        var manager = Object.FindAnyObjectByType<LevelFlowManager>();
        var room1 = FindRoomSpawner("RoomSpawner_01", "Room_01_Bottom");
        var room2 = FindRoomSpawner("RoomSpawner_02", "Room_02_Left");
        var room3 = FindRoomSpawner("RoomSpawner_03", "Room_03_Center");
        var room4 = FindRoomSpawner("RoomSpawner_04", "Room_04_Final");

        if (manager == null || room1 == null || room2 == null || room3 == null || room4 == null)
        {
            Debug.LogError("Map2PreparationTool: Thieu LevelFlowManager hoac RoomSpawner_01..04. Hay chay Prepare Map2 Scene truoc.");
            return;
        }

        Undo.RecordObject(manager, "Configure Redesigned Map2");
        Undo.RecordObject(room1, "Configure Room 1");
        Undo.RecordObject(room2, "Configure Room 2");
        Undo.RecordObject(room3, "Configure Room 3");
        Undo.RecordObject(room4, "Configure Room 4");

        manager.lockProgressionGatesOnStart = false;
        manager.autoStartRoomsByBounds = true;
        manager.progression = new List<ProgressionStep>
        {
            new ProgressionStep { room = room1, gateDoors = new List<Door>() },
            new ProgressionStep { room = room2, gateDoors = new List<Door>() },
            new ProgressionStep { room = room3, gateDoors = new List<Door>() },
            new ProgressionStep { room = room4, gateDoors = new List<Door>() },
        };

        ConfigureRoom(room1, "Room_01_Bottom", false, new Vector2(36f, 13f), 30, 15, "Door_01");
        ConfigureRoom(room2, "Room_02_Left", false, new Vector2(21f, 13f), 20, 10, "Door_02", "Door_03");
        ConfigureRoom(room3, "Room_03_Center", false, new Vector2(19f, 18f), 42, 18, "Door_04", "Door_05", "Door_08");
        ConfigureRoom(room4, "Room_04_Final", true, new Vector2(17f, 19f), 14, 7, "Door_06");
        AddEnemyPrefabs(room3, "Skeleton", "Map2_KnightGuard", "Map2_SlimeSoup");
        AddEnemyPrefabs(room4, "Bat", "Map2_KnightGuard", "Map2_SlimeSoup");
        ConfigureTrigger("RoomTrigger_04", "Trigger_01_Bottom", room1);
        ConfigureTrigger("RoomTrigger_03", "Trigger_02_Left", room2);
        ConfigureTrigger("RoomTrigger_02", "Trigger_03_Center", room3);
        ConfigureTrigger("RoomTrigger_01", "Trigger_04_Final", room4);
        KeepAllDoorsVisibleWhenOpen();

        CleanupLevelFlowManager();

        EditorUtility.SetDirty(manager);
        EditorUtility.SetDirty(room1);
        EditorUtility.SetDirty(room2);
        EditorUtility.SetDirty(room3);
        EditorUtility.SetDirty(room4);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());

        Debug.Log("Map2PreparationTool: Map2 moi da duoc cau hinh. Tat ca cong mo san; khi vao phong, chi cac Door trong RoomSpawner.doors bi khoa den khi clear.");
    }

    private static Transform FindObjectByName(string objectName)
    {
        foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            var found = FindChildRecursive(root.transform, objectName);
            if (found != null) return found;
        }

        return null;
    }

    private static Transform FindChildRecursive(Transform current, string objectName)
    {
        if (current.name == objectName) return current;

        foreach (Transform child in current)
        {
            var found = FindChildRecursive(child, objectName);
            if (found != null) return found;
        }

        return null;
    }

    private static Transform EnsureChild(Transform parent, string childName)
    {
        if (parent != null)
        {
            var existing = parent.Find(childName);
            if (existing != null) return existing;
        }
        else
        {
            var existingRoot = FindObjectByName(childName);
            if (existingRoot != null) return existingRoot;
        }

        var child = new GameObject(childName);
        Undo.RegisterCreatedObjectUndo(child, $"Create {childName}");
        if (parent != null)
        {
            child.transform.SetParent(parent, false);
        }

        return child.transform;
    }

    private static void OrganizeSpawners(Transform group)
    {
        var spawners = Object.FindObjectsByType<RoomSpawner>()
            .OrderBy(s => s.transform.position.y)
            .ThenBy(s => s.transform.position.x)
            .ToList();

        for (var i = 0; i < spawners.Count; i++)
        {
            var spawner = spawners[i];
            Undo.RecordObject(spawner.gameObject, "Organize RoomSpawner");
            spawner.gameObject.name = $"RoomSpawner_{i + 1:00}";
            spawner.transform.SetParent(group, true);
            spawner.isCleared = false;

            if (!spawner.isBossRoom)
            {
                spawner.totalEnemies = Mathf.Max(10, spawner.totalEnemies);
                spawner.maxAlive = Mathf.Clamp(spawner.maxAlive, 5, 20);
            }
        }
    }

    private static void OrganizeTriggers(Transform group)
    {
        var triggers = Object.FindObjectsByType<RoomTrigger>()
            .OrderBy(t => t.transform.position.y)
            .ThenBy(t => t.transform.position.x)
            .ToList();

        for (var i = 0; i < triggers.Count; i++)
        {
            var trigger = triggers[i];
            Undo.RecordObject(trigger.gameObject, "Organize RoomTrigger");
            trigger.gameObject.name = $"RoomTrigger_{i + 1:00}";
            trigger.transform.SetParent(group, true);

            var box = trigger.GetComponent<BoxCollider2D>();
            if (box != null)
            {
                box.isTrigger = true;
            }
        }
    }

    private static void OrganizeDoors(Transform group)
    {
        var doors = Object.FindObjectsByType<Door>()
            .OrderBy(d => d.transform.position.y)
            .ThenBy(d => d.transform.position.x)
            .ToList();

        for (var i = 0; i < doors.Count; i++)
        {
            var door = doors[i];
            Undo.RecordObject(door.gameObject, "Organize Door");
            door.gameObject.name = $"Door_{i + 1:00}";
            door.transform.SetParent(group, true);
        }
    }

    private static void CleanupLevelFlowManager()
    {
        var manager = Object.FindAnyObjectByType<LevelFlowManager>();
        if (manager == null) return;

        Undo.RecordObject(manager, "Cleanup LevelFlowManager");

        manager.progression = manager.progression
            .Where(step => step != null && step.room != null)
            .ToList();

        foreach (var step in manager.progression)
        {
            step.gateDoors = step.gateDoors?
                .Where(door => door != null)
                .Distinct()
                .ToList() ?? new List<Door>();
        }

        EditorUtility.SetDirty(manager);
    }

    private static void ConfigureRoom(RoomSpawner room, string roomName, bool isBossRoom, Vector2 roomSize, int totalEnemies, int maxAlive, params string[] doorNames)
    {
        room.gameObject.name = roomName;
        room.isBossRoom = isBossRoom;
        room.isCleared = false;
        room.roomSize = roomSize;
        room.totalEnemies = totalEnemies;
        room.maxAlive = maxAlive;
        room.lockDelay = 0.15f;
        room.doors = new List<Door>();

        foreach (var doorName in doorNames)
        {
            var door = FindComponentByName<Door>(doorName);
            if (door != null && !room.doors.Contains(door))
            {
                room.doors.Add(door);
            }
        }
    }

    private static void KeepAllDoorsVisibleWhenOpen()
    {
        foreach (var door in Object.FindObjectsByType<Door>())
        {
            Undo.RecordObject(door, "Keep Door Visible When Open");
            door.hideWhenUnlocked = false;
            EditorUtility.SetDirty(door);
        }
    }

    private static void AddEnemyPrefabs(RoomSpawner room, params string[] prefabNames)
    {
        if (room.enemyPrefabs == null)
        {
            room.enemyPrefabs = new List<GameObject>();
        }

        foreach (var prefabName in prefabNames)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/Enemies/{prefabName}.prefab");
            if (prefab != null && !room.enemyPrefabs.Contains(prefab))
            {
                room.enemyPrefabs.Add(prefab);
            }
        }
    }

    private static void ConfigureTrigger(string currentName, string newName, RoomSpawner room)
    {
        var trigger = FindComponentByName<RoomTrigger>(currentName) ?? FindComponentByName<RoomTrigger>(newName);
        if (trigger == null) return;

        Undo.RecordObject(trigger, "Configure Room Trigger");
        Undo.RecordObject(trigger.gameObject, "Rename Room Trigger");
        trigger.gameObject.name = newName;
        trigger.spawner = room;

        var box = trigger.GetComponent<BoxCollider2D>();
        if (box != null)
        {
            box.isTrigger = true;
        }

        EditorUtility.SetDirty(trigger);
    }

    private static T FindComponentByName<T>(string objectName) where T : Component
    {
        var target = FindObjectByName(objectName);
        return target != null ? target.GetComponent<T>() : null;
    }

    private static RoomSpawner FindRoomSpawner(params string[] names)
    {
        foreach (var name in names)
        {
            var room = FindComponentByName<RoomSpawner>(name);
            if (room != null) return room;
        }

        return null;
    }

    private static void EnsureLayoutGuides()
    {
        var setup = FindObjectByName(ToolRootName) ?? EnsureChild(null, ToolRootName);
        var guidesRoot = EnsureChild(setup, "Manual_Placement_Guides");

        CreateGuide(guidesRoot, "Guide_01_BottomRoom", new Vector3(0f, -18f, 0f), new Vector2(18f, 7f), new Color(0.25f, 0.85f, 1f, 1f));
        CreateGuide(guidesRoot, "Guide_02_Corridor_BottomToCenter", new Vector3(0f, -9f, 0f), new Vector2(4f, 11f), new Color(0.2f, 1f, 0.45f, 1f));
        CreateGuide(guidesRoot, "Guide_03_CenterRoom", new Vector3(0f, 0f, 0f), new Vector2(11f, 7f), new Color(0.2f, 1f, 0.45f, 1f));
        CreateGuide(guidesRoot, "Guide_04_Corridor_CenterToTop", new Vector3(0f, 9f, 0f), new Vector2(4f, 11f), new Color(0.2f, 1f, 0.45f, 1f));
        CreateGuide(guidesRoot, "Guide_05_TopRoom", new Vector3(0f, 18f, 0f), new Vector2(10f, 9f), new Color(0.75f, 0.75f, 0.75f, 1f));
        CreateGuide(guidesRoot, "Guide_06_Corridor_CenterToLeft", new Vector3(-10f, 0f, 0f), new Vector2(9f, 4f), new Color(0.55f, 0.25f, 1f, 1f));
        CreateGuide(guidesRoot, "Guide_07_LeftRoom", new Vector3(-21f, 0f, 0f), new Vector2(10f, 9f), new Color(0.65f, 0.95f, 1f, 1f));
        CreateGuide(guidesRoot, "Guide_08_Corridor_TopToBoss", new Vector3(11f, 18f, 0f), new Vector2(9f, 4f), new Color(1f, 0.35f, 0.2f, 1f));
        CreateGuide(guidesRoot, "Guide_09_BossRoom", new Vector3(21f, 18f, 0f), new Vector2(6f, 6f), new Color(1f, 0.65f, 0.1f, 1f));
    }

    private static void CreateGuide(Transform parent, string guideName, Vector3 position, Vector2 size, Color color)
    {
        var guide = parent.Find(guideName);
        if (guide == null)
        {
            var guideObject = new GameObject(guideName);
            Undo.RegisterCreatedObjectUndo(guideObject, $"Create {guideName}");
            guideObject.transform.SetParent(parent, false);
            guide = guideObject.transform;
        }

        Undo.RecordObject(guide.gameObject, "Update Map2 Guide");
        guide.position = position;

        var marker = guide.GetComponent<Map2GuideMarker>();
        if (marker == null)
        {
            marker = guide.gameObject.AddComponent<Map2GuideMarker>();
        }

        marker.size = size;
        marker.color = color;
        EditorUtility.SetDirty(marker);
    }

    private static void SelectObjectByName(string objectName)
    {
        var target = FindObjectByName(objectName);
        if (target == null)
        {
            Debug.LogWarning($"Map2PreparationTool: Khong tim thay {objectName} trong scene dang mo.");
            return;
        }

        Selection.activeGameObject = target.gameObject;
        EditorGUIUtility.PingObject(target.gameObject);
    }
}
