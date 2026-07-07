using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MovableObject
{
    [SerializeField]
    private float _rotationSpeed;

    private Weapon[] _weapons;

    private InputAction _leftStick;
    private InputAction _rightStick;

    protected override void Update()
    {
        var leftInput = (Vector3)_leftStick.ReadValue<Vector2>();
        if (leftInput.magnitude > 0f)
        {
            var direction = Quaternion.LookRotation(Vector3.forward, leftInput);
            transform.rotation = Quaternion.Lerp(transform.rotation, direction, _rotationSpeed * Time.deltaTime);
            MovePosition(transform.up);
        }

        var rightInput = (Vector3)_rightStick.ReadValue<Vector2>();
        if (rightInput.magnitude > 0)
        {
            foreach (Weapon weapon in _weapons)
            {
                weapon.Fire(rightInput);
            }
        }
    }

    protected override void Start()
    {
        base.Start();
        _leftStick = InputSystem.actions.FindAction("Move");
        _rightStick = InputSystem.actions.FindAction("Look");

        _weapons = GetComponentsInChildren<Weapon>();
    }
}
