using UnityEngine;

public class Bullet : AutoDeactivateObject
{
    [SerializeField]
    private int _damage;

    public void Activate(Vector2 direction)
    {
        transform.up = direction;
        gameObject.SetActive(true);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var destructable = other.gameObject.GetComponent<Destructable>();
        if (destructable is not null || !destructable.IsDestroyed)
        {
            destructable.DealDamage(_damage);
        }
        gameObject.SetActive(false);
    }
}
