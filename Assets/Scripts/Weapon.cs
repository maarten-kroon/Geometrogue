using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField]
    private Bullet _bulletPrefab;

    [SerializeField]
    private float _reloadSpeed = 0.5f;

    private Bullet[] _bullets;
    private float _timeSinceLastShot;

    private void Start()
    {
        _bullets = new Bullet[1000];

        for (int i = 0; i < _bullets.Length; i++)
        {
            var bullet = Instantiate(_bulletPrefab, transform.position, transform.rotation);
            bullet.gameObject.SetActive(false);
            _bullets[i] = bullet;
        }
    }

    private Bullet GetNextBullet()
    {
        foreach (Bullet bullet in _bullets)
        {
            if (!bullet.gameObject.activeInHierarchy)
            {
                return bullet;
            }
        }
        return null;
    }

    public void Fire(Vector2 direction)
    {
        if (Time.time > _timeSinceLastShot + _reloadSpeed)
        {
            var bullet = GetNextBullet();
            if (bullet != null)
            {
                bullet.transform.position = transform.position;
                bullet.Activate(direction);

                _timeSinceLastShot = Time.time;
            }
        }
    }
}

