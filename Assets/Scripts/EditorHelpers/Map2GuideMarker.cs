using UnityEngine;

public class Map2GuideMarker : MonoBehaviour
{
    public Vector2 size = new Vector2(8f, 6f);
    public Color color = Color.cyan;

    private void OnDrawGizmos()
    {
        Gizmos.color = color;
        Gizmos.DrawWireCube(transform.position, new Vector3(size.x, size.y, 0f));
    }
}
