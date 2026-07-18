using UnityEngine;

public class Map3LevelManager : MonoBehaviour
{
    public static Map3LevelManager Instance;

    [Header("Player Settings (Mô phỏng chức năng của Hiếu)")]
    [Tooltip("Prefab của nhân vật đã chọn")]
    public GameObject selectedPlayerPrefab;
    [Tooltip("Vị trí spawn nhân vật")]
    public Transform playerSpawnPoint;

    [Header("Base Stats Map 3 (Hardest)")]
    public int baseEnemyHP = 150;
    public int baseEnemyDamage = 15;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        SpawnPlayer();
    }

    public void SetPlayerPrefab(GameObject playerPrefab)
    {
        selectedPlayerPrefab = playerPrefab;
    }

    private void SpawnPlayer()
    {
        // Kiểm tra xem đã có Prefab nhân vật và vị trí Spawn chưa
        if (selectedPlayerPrefab != null && playerSpawnPoint != null)
        {
            GameObject spawnedPlayer = Instantiate(selectedPlayerPrefab, playerSpawnPoint.position, Quaternion.identity);
            
            // Ép buộc thêm script di chuyển nếu chưa có (vì Skeleton là quái vật)
            if (spawnedPlayer.GetComponent<PlayerMove>() == null)
            {
                spawnedPlayer.AddComponent<PlayerMove>();
            }
            
            // Ép buộc thêm Rigidbody2D để di chuyển được
            Rigidbody2D rb = spawnedPlayer.GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = spawnedPlayer.AddComponent<Rigidbody2D>();
            }
            rb.gravityScale = 0; // Tắt trọng lực để không bị rơi
            
            // Đảm bảo có Collider để không rớt xuống vực (tùy chọn)
            if (spawnedPlayer.GetComponent<Collider2D>() == null)
            {
                spawnedPlayer.AddComponent<BoxCollider2D>();
            }

            // Gắn tag Player để Camera nhận diện
            spawnedPlayer.tag = "Player";

            Debug.Log("Đã spawn nhân vật: " + selectedPlayerPrefab.name + " và ép thêm nút di chuyển!");
        }
        else
        {
            // Thay vì spawn Cube, ta tự động tìm Prefab Player Tarkus vừa được tạo
            GameObject fallbackPrefab = Resources.Load<GameObject>("Player"); // Thử tìm trong Resources
            
            #if UNITY_EDITOR
            if (fallbackPrefab == null) {
                fallbackPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Player.prefab");
            }
            #endif

            if (fallbackPrefab != null)
            {
                GameObject tempPlayer = Instantiate(fallbackPrefab);
                tempPlayer.name = "Tarkus_Player";
                if (playerSpawnPoint != null) tempPlayer.transform.position = playerSpawnPoint.position;
                Debug.Log("Đã tạo Tarkus Player tự động!");
            }
            else
            {
                // Fallback cuối cùng nếu lỗi
                GameObject tempPlayer = GameObject.CreatePrimitive(PrimitiveType.Cube);
                tempPlayer.name = "Mock_Player";
                if (playerSpawnPoint != null) tempPlayer.transform.position = playerSpawnPoint.position;
                
                tempPlayer.AddComponent<PlayerMove>();
                Rigidbody2D tempRb = tempPlayer.AddComponent<Rigidbody2D>();
                tempRb.gravityScale = 0;
                tempPlayer.tag = "Player";
                Debug.Log("Đã tạo Mock Player (Khối vuông) vì không tìm thấy Prefab!");
            }
        }
    }

    // Các hàm này được gọi bởi quái vật (EnemyBase.cs) để tính toán sức mạnh ở Map 3
    // Máu = Máu cơ bản của Map 3 (150) + Máu gốc của loại quái vật đó
    public int GetMap3HP(int originalHP)
    {
        return baseEnemyHP + originalHP;
    }

    // Sát thương = Sát thương cơ bản Map 3 (15) + Sát thương gốc
    public int GetMap3Damage(int originalDamage)
    {
        return baseEnemyDamage + originalDamage;
    }

    public void WinGame()
    {
        Debug.Log("CHÚC MỪNG! BẠN ĐÃ TIÊU DIỆT BOSS VÀ PHÁ ĐẢO GAME!");

        // Tạo UI chiến thắng động để dễ dàng kiểm tra
        GameObject canvasObj = new GameObject("WinCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        GameObject textObj = new GameObject("WinText");
        textObj.transform.SetParent(canvasObj.transform);
        UnityEngine.UI.Text winText = textObj.AddComponent<UnityEngine.UI.Text>();
        winText.text = "CHÚC MỪNG!\nBẠN ĐÃ PHÁ ĐẢO MAP 3";
        winText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        winText.fontSize = 50;
        winText.alignment = TextAnchor.MiddleCenter;
        winText.color = Color.yellow;
        
        RectTransform rt = winText.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 0);
        rt.anchorMax = new Vector2(1, 1);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
