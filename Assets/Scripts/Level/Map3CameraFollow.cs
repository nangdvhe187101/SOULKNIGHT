using UnityEngine;

public class Map3CameraFollow : MonoBehaviour
{
    private Transform playerTransform;

    void LateUpdate()
    {
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }
        else
        {
            // Camera đi theo nhân vật, luôn giữ Z = -10
            transform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, -10f);
        }
    }
}
