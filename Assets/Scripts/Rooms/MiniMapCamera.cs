using UnityEngine;

public class MiniMapCamera : MonoBehaviour
{
    public Transform player;

    void LateUpdate()
    {
        if (player == null)
        {
            // Tự tìm Player nếu chưa gán
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
            return;
        }

        // Camera follow player (chỉ X và Y, giữ nguyên Z)
        transform.position = new Vector3(
            player.position.x,
            player.position.y,
            transform.position.z
        );
    }
}