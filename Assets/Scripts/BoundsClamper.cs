using UnityEngine;

public class BoundsClamper : MonoBehaviour, IOutOfBoundsHandler
{
    public Vector2 Bounds { get; set; }

    private void Start()
    {
        var backgroundExtents = Background.Extents;
        var gameObjectSize = GetComponent<Renderer>().bounds.extents;
        var maxExtent = Mathf.Max(gameObjectSize.x, gameObjectSize.y);

        Bounds = new Vector2(backgroundExtents.x - maxExtent, backgroundExtents.y - maxExtent);
    }

    public void HandleOutOfBounds(ref Vector2 position)
    {
        position.x = Mathf.Clamp(position.x, -Bounds.x, Bounds.x);
        position.y = Mathf.Clamp(position.y, -Bounds.y, Bounds.y);
    }
}
