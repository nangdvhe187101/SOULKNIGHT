using UnityEngine;

public class DamagePopupManager : MonoBehaviour
{
    public static DamagePopupManager Instance;

    public GameObject damagePopupPrefab;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ShowDamage(int damage, Vector3 worldPosition)
    {
        if (damagePopupPrefab == null) return;

        GameObject popup = Instantiate(damagePopupPrefab, transform);

        // Convert vị trí quái (world) → vị trí trong Canvas
        Vector2 screenPos = Camera.main.WorldToScreenPoint(worldPosition);
        RectTransform canvasRect = GetComponent<RectTransform>();
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect, screenPos, null, out Vector2 localPos
        );

        RectTransform popupRect = popup.GetComponent<RectTransform>();
        if (popupRect != null)
            popupRect.localPosition = localPos + new Vector2(
                Random.Range(-30f, 30f), // random lệch trái/phải chút
                50f                      // hiện cao hơn vị trí quái
            );

        DamagePopup dp = popup.GetComponent<DamagePopup>();
        if (dp != null) dp.Setup(damage);
    }
}