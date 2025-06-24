using UnityEngine;
using UnityEngine.InputSystem;

public class VacuumMovement : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    private Vector2 _moveInput;
    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputValue value)
    {
        _moveInput = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = _moveInput * _speed;
    }

    private void Update()
    {
        RotateSprite();
    }

    private void RotateSprite()
    {
        if (_moveInput != Vector2.zero)
        {
            float angle = Mathf.Atan2(_moveInput.y, _moveInput.x) * Mathf.Rad2Deg + 90f;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }
}
