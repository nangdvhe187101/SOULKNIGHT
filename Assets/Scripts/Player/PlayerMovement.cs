using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Di chuyển")]
    public float moveSpeed = 5f;
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;

    [Header("Vũ khí")]
    public WeaponSystem weaponSystem;

    [HideInInspector] public Vector2 moveDirection = Vector2.down;
    [HideInInspector] public Vector2 aimDirection = Vector2.down;

    void Update()
    {
        HandleInput();
        HandleShooting();
    }

    void FixedUpdate()
    {
        Move();
    }

    void HandleInput()
    {
        moveDirection = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        ).normalized;

        if (moveDirection != Vector2.zero)
        {
            aimDirection = moveDirection;

            if (moveDirection.x < 0)
                spriteRenderer.flipX = true;
            else if (moveDirection.x > 0)
                spriteRenderer.flipX = false;
        }

        if (weaponSystem != null)
            weaponSystem.UpdateAimDirection(aimDirection);
    }

    void HandleShooting()
    {
        if (Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0))
        {
            if (weaponSystem != null)
                weaponSystem.TryShoot();
        }
    }

    void Move()
    {
        if (moveDirection != Vector2.zero)
            rb.linearVelocity = moveDirection * moveSpeed;
        else
            rb.linearVelocity = Vector2.zero; // dừng hẳn, không trôi
    }
}