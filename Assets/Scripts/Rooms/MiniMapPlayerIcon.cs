using UnityEngine;
using UnityEngine.UI;

public class MiniMapPlayerIcon : MonoBehaviour
{
    public Camera miniMapCamera;
    public RectTransform miniMapRect;
    private RectTransform iconRect;
    private Transform player;

    void Start()
    {
        iconRect = GetComponent<RectTransform>();
    }

    void LateUpdate()
    {
        // Tự tìm Player nếu chưa có
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
            return;
        }

        if (miniMapCamera == null) return;

        // Chuyển vị trí Player sang minimap
        Vector3 viewportPos = miniMapCamera.WorldToViewportPoint(player.position);
        iconRect.anchoredPosition = new Vector2(
            (viewportPos.x - 0.5f) * miniMapRect.sizeDelta.x,
            (viewportPos.y - 0.5f) * miniMapRect.sizeDelta.y
        );
    }
}