using UnityEngine;

public interface IOutOfBoundsHandler
{
    Vector2 Bounds { get; set; }

    Vector2 GetBounds();
    
    void HandleOutOfBounds(ref Vector2 position);

    bool IsOutOfBounds(Vector2 position)
    {
        return position.x > Bounds.x || position.x < -Bounds.x || position.y > Bounds.y || position.y < -Bounds.y;
    }
}
