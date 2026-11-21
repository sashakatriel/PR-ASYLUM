using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private Camera _camera;
    private CharacterController _characterController;

    [Header("Movement")]
    public float gravity = 17.5f;
    public float breakingSpeed = 7.5f;
    public float movementSpeed = 60.0f;
    public float runSpeed = 90.0f;
    public float jumpSpeed = 22.00f;
    public float maxFallSpeed = 300.0f;
    private float _fallSpeed = 0;

    private bool _isGround = false;
    private bool _isRun = false;
    private bool _isSit = false;

    [Header("Camera")]
    public float maxCameraRotationX = 89.0f;
    public float minCameraRotationX = -89.0f;
    private float _cameraRotationX = 0;
    public float mouseSensitivity = 9.0f;

    private Vector3 _velocity = Vector3.zero;

    void Start()
    {
        _camera = Camera.main;
        _characterController = GetComponent<CharacterController>();
    }

    public void Move(Vector3 direction)
    {
        _velocity += direction * (!_isRun ? movementSpeed : runSpeed) * Time.deltaTime;
    }

    public void Push(Vector3 force)
    {
        _velocity += force;
    }

    void UpdateMovement()
    {
        Vector3 direction = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
        {
            direction += transform.forward;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            direction -= transform.forward;
        }

        if (Input.GetKey(KeyCode.A))
        {
            direction -= transform.right;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            direction += transform.right;
        }

        if (_characterController.isGrounded)
        {
            _isGround = true;
        }

        if (direction.magnitude > 0.1f)
        {
            if (_isGround && Input.GetKeyDown(KeyCode.LeftShift))
            {
                _isRun = !_isRun;
            }

            Move(direction.normalized);
        }
        else
        {
            _isRun = false;
        }

        if (_isGround && Input.GetKeyDown(KeyCode.Space))
        {
            _isGround = false;
            Push(Vector3.up * jumpSpeed);
        }

        /*_characterController.Move(_velocity + (Vector3.down * _fallSpeed) * Time.deltaTime);

        if (_isGround){
            _fallSpeed = 0;
        }else{
            _fallSpeed = Mathf.Max(_fallSpeed + gravity * Time.deltaTime, maxFallSpeed);
        }

        _velocity = Vector3.Lerp(_velocity, Vector3.zero, Time.deltaTime * breakingSpeed);*/

        // 1. Обновляем вертикальную скорость
        if (_isGround)
        {
            _fallSpeed = 0f;
        }
        else
        {
            _fallSpeed += gravity * Time.deltaTime;       // gravity > 0
            _fallSpeed = Mathf.Min(_fallSpeed, maxFallSpeed);
        }

        // 2. Обновляем горизонталь (торможение)
        float t = Mathf.Clamp01(breakingSpeed * Time.deltaTime);
        _velocity = Vector3.Lerp(_velocity, Vector3.zero, t);

        // 3. Собираем смещение и двигаем
        Vector3 displacement = (_velocity + Vector3.down * _fallSpeed) * Time.deltaTime;
        _characterController.Move(displacement);
    }

    void UpdateCamera()
    {
        transform.eulerAngles += Vector3.up * Input.GetAxis("Mouse X") * mouseSensitivity;
        _cameraRotationX = Mathf.Clamp(_cameraRotationX - Input.GetAxis("Mouse Y") * mouseSensitivity, minCameraRotationX, maxCameraRotationX);
        _camera.transform.localEulerAngles = new Vector3(_cameraRotationX, 0, 0);

    }

    void Update()
    {
        UpdateMovement();
        UpdateCamera();
    }
}
