using UnityEngine;

public class Shield : MonoBehaviour
{
    [Header("Chỉ số khiên")]
    public int shieldAmount = 20;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Debug.Log($"Nhặt được khiên, +{shieldAmount} giáp (chưa gắn vào Player).");

        Destroy(gameObject);
    }
}