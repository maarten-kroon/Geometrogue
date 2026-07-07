using UnityEngine;

public abstract class MovableObject : MonoBehaviour
{
    [SerializeField]
    protected float _movementSpeed;
    
    protected virtual void Update()
    {
        MovePosition(transform.up);
    }

    protected virtual void MovePosition(Vector2 movement)
    {
        var newPosition = (Vector2)transform.position + (movement * _movementSpeed * Time.deltaTime);              
        transform.position = newPosition;
    }
}
