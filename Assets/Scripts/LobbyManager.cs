using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using Unity.Cinemachine;
using System.Collections;

public class LobbyManager : MonoBehaviour
{
    [Header("Chuyển nhân vật")]
    public int currentIndex = 0;
    [Header("Danh sách nhân vật")]
    public CharacterSelector[] allCharacters;   

    [Header("Panel")]
    public GameObject panelSelectPlayer;

    [Header("UI - Tên")]
    public TextMeshProUGUI characterNameText;

    [Header("UI - Stats")]
    public Slider hpBar;
    public Slider shieldBar;
    public Slider energyBar;
    public TextMeshProUGUI hpValueText;
    public TextMeshProUGUI shieldValueText;
    public TextMeshProUGUI energyValueText;

    [Header("UI - Sao")]
    public Image[] stars;
    public Color starOnColor = new Color(1f, 0.85f, 0f);
    public Color starOffColor = new Color(0.3f, 0.3f, 0.3f);

    [Header("Scene")]
    public string gameSceneName = "GameScene";

    [Header("UI - Vũ khí")]
    public Image weaponIconImage;

    [Header("UI - Chiêu thức")]
    public Image skillIconImage;
    public TextMeshProUGUI skillNameText;
    public TextMeshProUGUI skillDescriptionText;
    private CharacterSelector selectedCharacter;

    [Header("Camera Zoom")]
    public CinemachineCamera lobbyCamera;
    public float defaultZoomSize = 6f;
    public float characterZoomSize = 3f;
    public float zoomSpeed = 5f;

    [Header("Nút Shop")]
    public GameObject shopButton;

    private Coroutine zoomRoutine;

    void Start()
    {
        // Gán LobbyManager vào tất cả nhân vật
        foreach (var c in allCharacters)
            c.lobbyManager = this;

        // Ẩn panel lúc đầu
        panelSelectPlayer.SetActive(false);
    }

    // Gọi khi click vào nhân vật
    public void OnCharacterClicked(CharacterSelector character)
    {
        // Tìm index của nhân vật được click
        for (int i = 0; i < allCharacters.Length; i++)
        {
            if (allCharacters[i] == character)
            {
                currentIndex = i;
                break;
            }
        }
        SelectCharacter(character);
    }

    // Nút BẮT ĐẦU
    public void OnStartButtonClicked()
    {
        if (selectedCharacter == null) return;
        CharacterData d = selectedCharacter.data;

        // Lưu thông tin nhân vật
        PlayerPrefs.SetInt("SelectedCharacterIndex", d.characterIndex);
        PlayerPrefs.SetString("SelectedCharacterName", d.characterName);
        PlayerPrefs.SetInt("SelectedCharacterHp", d.hpValue);
        PlayerPrefs.SetInt("SelectedCharacterShield", d.shieldValue);
        PlayerPrefs.SetInt("SelectedCharacterEnergy", d.energyValue);
        PlayerPrefs.Save();

        // Chuyển sang GameScene
        SceneManager.LoadScene("SampleScene");
    }

    // Nút BACK
    public void OnBackButtonClicked()
    {
        selectedCharacter = null;
        ZoomTo(null, defaultZoomSize);
        panelSelectPlayer.SetActive(false);

        // Hiện lại nút shop
        if (shopButton != null)
            shopButton.SetActive(true);
    }

    void ZoomTo(Transform target, float targetSize)
    {
        if (zoomRoutine != null) StopCoroutine(zoomRoutine);
        zoomRoutine = StartCoroutine(ZoomRoutine(target, targetSize));
    }

    IEnumerator ZoomRoutine(Transform target, float targetSize)
    {
        if (target != null)
            lobbyCamera.Follow = target;

        float startSize = lobbyCamera.Lens.OrthographicSize;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * zoomSpeed;
            var lens = lobbyCamera.Lens;
            lens.OrthographicSize = Mathf.Lerp(startSize, targetSize, t);
            lobbyCamera.Lens = lens;
            yield return null;
        }
    }
    // Nút mũi tên PHẢI
    public void OnNextCharacter()
    {
        currentIndex++;
        if(currentIndex >= allCharacters.Length) currentIndex = 0;
        SelectCharacter(allCharacters[currentIndex]);
    }

    // Nút mũi tên TRÁI
    public void OnPrevCharacter()
    {
        currentIndex--;
        if (currentIndex < 0)
            currentIndex = allCharacters.Length - 1; // quay về cuối
        SelectCharacter(allCharacters[currentIndex]);
    }

    // Hàm chọn nhân vật chung (dùng cho cả click trực tiếp lẫn mũi tên)
    void SelectCharacter(CharacterSelector character)
    {
        selectedCharacter = character;
        CharacterData d = character.data;

        characterNameText.text = d.characterName;

        hpBar.value = hpBar.maxValue;
        shieldBar.value = shieldBar.maxValue;
        energyBar.value = energyBar.maxValue;

        hpValueText.text = d.hpValue.ToString();
        shieldValueText.text = d.shieldValue.ToString();
        energyValueText.text = d.energyValue.ToString();

        for (int i = 0; i < stars.Length; i++)
            stars[i].color = (i < d.starRating) ? starOnColor : starOffColor;

        weaponIconImage.sprite = d.weaponIcon;
        weaponIconImage.enabled = d.weaponIcon != null;

        skillIconImage.sprite = d.skillIcon;
        skillIconImage.enabled = d.skillIcon != null;
        skillNameText.text = d.skillName;
        skillDescriptionText.text = d.skillDescription;

        ZoomTo(character.transform, characterZoomSize);
        panelSelectPlayer.SetActive(true);

        if (shopButton != null)
            shopButton.SetActive(false);

        panelSelectPlayer.SetActive(true);
    }
}