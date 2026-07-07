using UnityEngine;

public class KamikazeBehaviour : MovableObject
{
    [SerializeField]
    private Player _player;

    [SerializeField]
    private int _rotationSpeed;

    public GameObject GameObject => gameObject;

    private void Start()
    {
        _player = FindAnyObjectByType<Player>();
    }

    protected override void Update()
    {
        RotateTowards(_player.transform.position);
        MovePosition(transform.up);
    }

    private void RotateTowards(Vector3 target)
    {
        var relativePosition = transform.position - target;
        var angle = Mathf.Atan2(relativePosition.y, relativePosition.x) * Mathf.Rad2Deg + 90;
        Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
    }
}
