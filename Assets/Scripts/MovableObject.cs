using UnityEngine;

public abstract class MovableObject : MonoBehaviour
{
    [SerializeField]
    private float _movementSpeed;
    
    protected Vector2 _bounds;

    private IOutOfBoundsHandler _outOfBoundsHandler;

    protected virtual void Start()
    {
        _outOfBoundsHandler = gameObject.GetComponent<IOutOfBoundsHandler>();
    }

    protected virtual void Update()
    {
        MovePosition(transform.up);
    }

    protected void MovePosition(Vector2 movement)
    {
        var newPosition = (Vector2)transform.position + (movement * _movementSpeed * Time.deltaTime);

        if (_outOfBoundsHandler is not null && _outOfBoundsHandler.IsOutOfBounds(newPosition))
        {
            _outOfBoundsHandler.HandleOutOfBounds(ref newPosition);
        }                 
        transform.position = newPosition;
    }
}
