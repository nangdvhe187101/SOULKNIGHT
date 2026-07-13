using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;
    Rigidbody2D rb;

    void Start() => rb = GetComponent<Rigidbody2D>();

    void Update()
    {
        Vector2 move = Vector2.zero;

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            move.y = 1;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            move.y = -1;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            move.x = -1;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            move.x = 1;

        rb.linearVelocity = move.normalized * speed;

        // Cheat: nhấn K để giết hết quái trong scene
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            KillAllEnemies();
        }
    }

    void KillAllEnemies()
    {
        EnemyBase[] enemies = FindObjectsByType<EnemyBase>();
        foreach (var enemy in enemies)
        {
            enemy.TakeDamage(999999);
        }
        Debug.Log($"[Cheat] Đã giết {enemies.Length} quái.");
    }
}