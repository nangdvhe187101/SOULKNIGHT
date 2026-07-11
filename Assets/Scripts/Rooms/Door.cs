using UnityEngine;

public class Door : MonoBehaviour
{
    private Collider2D col;
    private SpriteRenderer sr;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();

        gameObject.SetActive(false);
    }

    public void LockDoor()
    {
        gameObject.SetActive(true);
        col.enabled = true;
    }

    public void UnlockDoor()
    {
        gameObject.SetActive(false);
    }
}