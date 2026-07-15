using UnityEngine;

public class Door : MonoBehaviour
{
    [Tooltip("Keep this off for Map2: an open gate stays visible but does not block the player.")]
    public bool hideWhenUnlocked = false;

    private Collider2D col;
    private SpriteRenderer sr;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();

        UnlockDoor();
    }

    public void LockDoor()
    {
        gameObject.SetActive(true);

        if (sr != null)
        {
            sr.enabled = true;
        }

        if (col != null)
        {
            col.enabled = true;
        }
    }

    public void UnlockDoor()
    {
        gameObject.SetActive(true);

        if (col != null)
        {
            col.enabled = false;
        }

        if (sr != null)
        {
            sr.enabled = !hideWhenUnlocked;
        }
    }
}
