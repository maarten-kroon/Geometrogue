using UnityEngine;

public class ClampedObject : MovableObject, IOutOfBoundsHandler
{
    public Vector2 Bounds { get; set; }

    protected virtual void Start()
    {        
        Bounds = GetBounds();        
    }

    public Vector2 GetBounds()
    {
        var backgroundExtents = Background.Extents;
        var gameObjectSize = GetComponent<Renderer>().bounds.extents;
        var maxExtent = Mathf.Max(gameObjectSize.x, gameObjectSize.y);

        return new Vector2(backgroundExtents.x - maxExtent, backgroundExtents.y - maxExtent);
    }

    public void HandleOutOfBounds(ref Vector2 position)
    {
        position.x = Mathf.Clamp(position.x, -Bounds.x, Bounds.x);
        position.y = Mathf.Clamp(position.y, -Bounds.y, Bounds.y);
    }

    protected override void MovePosition(Vector2 movement)
    {
        var newPosition = (Vector2)transform.position + (movement * _movementSpeed * Time.deltaTime);

        if (((IOutOfBoundsHandler)this).IsOutOfBounds(newPosition))
        {
            HandleOutOfBounds(ref newPosition);
        }
        transform.position = newPosition;
    }
}
