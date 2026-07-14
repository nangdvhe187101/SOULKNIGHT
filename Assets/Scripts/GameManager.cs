using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public GameObject gameOverPanel;
    public GameObject pausePanel;
    public TextMeshProUGUI coinRewardText; // thêm dòng này

    private bool isPaused = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();
    }

    // ===== GAME OVER =====
    public void ShowGameOver()
    {
        // Lưu xu vào PlayerPrefs (cộng dồn với xu cũ)
        int currentCoins = CoinManager.Instance != null ? CoinManager.Instance.GetTotalCoins() : 0;
        int savedCoins = PlayerPrefs.GetInt("TotalCoins", 0);
        PlayerPrefs.SetInt("TotalCoins", savedCoins + currentCoins);
        PlayerPrefs.Save();

        if (coinRewardText != null)
            coinRewardText.text = $"{currentCoins}";

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void OnRestartClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnMenuClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("CharacterLobby");
    }

    // ===== PAUSE =====
    public void TogglePause()
    {
        if (gameOverPanel != null && gameOverPanel.activeSelf) return;

        isPaused = !isPaused;
        if (pausePanel != null) pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void OnResumeClicked()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    
}