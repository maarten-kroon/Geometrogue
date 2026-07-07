using UnityEngine;

public class AutoDeactivateObject : MovableObject, IOutOfBoundsHandler
{
    public Vector2 Bounds { get; set; }

    private void Start()
    {
        Bounds = GetBounds();
    }

    public Vector2 GetBounds()
    {
        var backgroundExtents = Background.Extents;
        var gameObjectSize = GetComponent<Renderer>().bounds.extents;

        return new Vector2(backgroundExtents.x + gameObjectSize.x, backgroundExtents.y + gameObjectSize.y);
    }

    public void HandleOutOfBounds(ref Vector2 position)
    {
        gameObject.SetActive(false);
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
