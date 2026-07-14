using UnityEngine;

public class CharacterSelector : MonoBehaviour
{
    public CharacterData data;

    [HideInInspector]
    public LobbyManager lobbyManager;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    void OnMouseEnter()
    {
        if (spriteRenderer != null)
            spriteRenderer.color = new Color(1f, 1f, 0.5f);
    }

    void OnMouseExit()
    {
        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;
    }

    void OnMouseDown()
    {
        if (lobbyManager != null)
            lobbyManager.OnCharacterClicked(this);
    }
}