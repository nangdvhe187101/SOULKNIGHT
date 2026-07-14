using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    private TextMeshProUGUI text;
    private float moveSpeed = 1.5f;
    private float lifetime = 0.8f;
    private float elapsed = 0f;
    private Color startColor;

    void Awake()
    {
        text = GetComponentInChildren<TextMeshProUGUI>();
        if (text != null) startColor = text.color;
    }

    public void Setup(int damage)
    {
        if (text != null)
            text.text = "-" + damage;
    }

    void Update()
    {
        elapsed += Time.deltaTime;

        // Bay lên
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        // Mờ dần
        float alpha = Mathf.Lerp(1f, 0f, elapsed / lifetime);
        if (text != null)
            text.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

        // Tự xóa
        if (elapsed >= lifetime)
            Destroy(gameObject);
    }
}