using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [Header("Scene tiếp theo")]
    public string nextSceneName;
    [Header("Trạng thái ban đầu")]
    public bool isLocked = true;
    [Header("Hiệu ứng hình ảnh (tùy chọn)")]
    public Color lockedColor = new Color(1f, 1f, 1f, 0.35f);
    public Color unlockedColor = Color.white;

    private Collider2D col;
    private SpriteRenderer sr;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();

        if (col == null)
        {
            Debug.LogWarning($"{name}: LevelExitDoor cần 1 Collider2D (tick sẵn 'Is Trigger') để phát hiện Player đi vào cổng.");
        }

        ApplyState();
    }

    public void Unlock()
    {
        isLocked = false;
        ApplyState();
    }

    public void Lock()
    {
        isLocked = true;
        ApplyState();
    }

    void ApplyState()
    {
        if (col != null) col.enabled = !isLocked;

        if (sr != null) sr.color = isLocked ? lockedColor : unlockedColor;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isLocked) return;
        if (!other.CompareTag("Player")) return;

        if (string.IsNullOrEmpty(nextSceneName))
        {
            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}
