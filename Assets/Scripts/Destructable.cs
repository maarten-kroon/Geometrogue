using UnityEngine;

public class Destructable : MonoBehaviour
{
    [SerializeField]
    private int _hitPoints;

    public bool IsDestroyed { get; set; }

    [SerializeField]
    private GameObject _destructionParticles;

    public void DealDamage(int damage)
    {
        _hitPoints -= damage;
        if (_hitPoints <= 0)
        {
            IsDestroyed = true;
            Instantiate(_destructionParticles, transform.position, transform.rotation);
            gameObject.SetActive(false);
        }
    }
}
