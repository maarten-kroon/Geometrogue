using UnityEngine;

public interface IOutOfBoundsHandler
{
    Vector2 Bounds { get; set; }
    
    public void HandleOutOfBounds(ref Vector2 position);

    public bool IsOutOfBounds(Vector2 position)
    {
        return position.x > Bounds.x || position.x < -Bounds.x || position.y > Bounds.y || position.y < -Bounds.y;
    }
}
