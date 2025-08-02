using UnityEngine;

public class DriveCar : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _frontTire;
    [SerializeField] private Rigidbody2D _backTire;
    [SerializeField] private float _speed = 10f;
    [SerializeField] private Rigidbody2D _carBody;
    [SerializeField] private float _rotationSpeed = 100f;

    private float _moveInput;

    private void Update()
    {
        _moveInput = Input.GetAxis("Horizontal");
    }


    private void FixedUpdate()
    {
        _frontTire.AddTorque(-_moveInput * _speed * Time.fixedDeltaTime);
        _backTire.AddTorque(-_moveInput * _speed * Time.fixedDeltaTime);

        _carBody.AddTorque(_moveInput * _rotationSpeed * Time.fixedDeltaTime);
    }
}
