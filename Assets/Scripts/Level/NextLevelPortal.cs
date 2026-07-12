using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevelPortal : MonoBehaviour
{
    [Tooltip("Tên của Scene bản đồ tiếp theo (vd: Map2Scene, Map3Scene)")]
    public string nextMapSceneName;

    void OnTriggerEnter2D(Collider2D other)
    {
        // Khi người chơi chạm vào cổng dịch chuyển
        if (other.CompareTag("Player"))
        {
            if (!string.IsNullOrEmpty(nextMapSceneName))
            {
                Debug.Log("Đang chuyển sang: " + nextMapSceneName);
                SceneManager.LoadScene(nextMapSceneName);
            }
            else
            {
                // Nếu không có map tiếp theo (ở Map 3), gọi hàm WinGame
                if (Map3LevelManager.Instance != null)
                {
                    Map3LevelManager.Instance.WinGame();
                }
                else
                {
                    Debug.Log("PHÁ ĐẢO GAME!");
                }
            }
        }
    }
}
