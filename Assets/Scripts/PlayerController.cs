using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private Camera _camera = null;
    private CharacterController _characterController = null;

    [Header("Movement")]
    public float gravity = 17.5f;
    public float breakingSpeed = 7.5f;
    public float movementSpeed = 60.0f;
    public float seatedMovementSpeedMultiplier = 0.7f;
    public float runMovementSpeedMultiplier = 1.3f;
    public float jumpSpeed = 22.00f;
    public float seatedJumpSpeedMultiplier = 0.7f;
    public float maxFallSpeed = 300.0f;

    private Vector3 _velocity = Vector3.zero;
    private float _fallSpeed = 0.0f;
    private bool _isGround = false;
    private bool _isRun = false;
    private bool _isSit = false;

    [Header("Camera")]
    public float maxCameraRotationX = 89.0f;
    public float minCameraRotationX = -89.0f;
    public float mouseSensitivity = 9.0f;

    private float _cameraRotationX = 0;

    void Start()
    {
        _camera = Camera.main;
        _characterController = GetComponent<CharacterController>();
    }

    public bool IsRun()
    {
        return _isRun;
    }

    public bool IsSit()
    {
        return _isSit;
    }

    public float GetMovementSpeedWithMultiplier()
    {
        if (_isSit)
        {
            return movementSpeed * seatedMovementSpeedMultiplier;

        }
        else if (_isRun)
        {
            return movementSpeed * runMovementSpeedMultiplier;
        }
        else
        {
            return movementSpeed;
        }
    }

    public float GetJumpSpeedWithMultiplier()
    {
        if (_isSit)
        {
            return jumpSpeed * seatedJumpSpeedMultiplier;

        }
        else
        {
            return jumpSpeed;
        }
    }

    public void Move(Vector3 direction)
    {
        _velocity += direction * GetMovementSpeedWithMultiplier() * Time.deltaTime;
    }

    public void Push(Vector3 force)
    {
        _velocity += force;
    }

    [Header("Ground Check")]
    public float groundCheckRadius = 0.45f;
    public float groundCheckDistance = 0.1f;
    public LayerMask groundMask = ~0;

    void OnDrawGizmosSelected()
    {
        if (!_characterController)
            _characterController = GetComponent<CharacterController>();

        if (!_characterController)
            return;

        Bounds bounds = _characterController.bounds;

        Vector3 origin = new Vector3(
            bounds.center.x,
            bounds.min.y + groundCheckRadius,
            bounds.center.z
        );

        Vector3 end = origin + Vector3.down * groundCheckDistance;

        Gizmos.color = Color.greenYellow;
        Gizmos.DrawWireSphere(origin, groundCheckRadius);
        Gizmos.DrawLine(origin, end);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(end, groundCheckRadius);

    }

    private bool IsGround()
    {
        Bounds bounds = _characterController.bounds;

        Vector3 origin = new Vector3(
            bounds.center.x,
            bounds.min.y + groundCheckRadius,
            bounds.center.z
        );

        //float groundCheckDistance = 0.15f;

        //LayerMask groundMask = ~0;

        return Physics.SphereCast(
            origin,
            groundCheckRadius,
            Vector3.down,
            out _,
            groundCheckDistance,
            groundMask,
            QueryTriggerInteraction.Ignore
        );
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

        _isGround = IsGround();

        /*if (_characterController.isGrounded)
        {
            _isGround = true;
        }*/

        //_isGround = _characterController.isGrounded;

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
            Push(Vector3.up * GetJumpSpeedWithMultiplier());
        }

        if (_isGround)
        {
            _fallSpeed = 0f;
        }
        else
        {
            _fallSpeed = Mathf.Min(_fallSpeed + gravity * Time.deltaTime, maxFallSpeed);
        }
        _velocity = Vector3.Lerp(_velocity, Vector3.zero, Mathf.Clamp01(breakingSpeed * Time.deltaTime));
        _characterController.Move((_velocity + Vector3.down * _fallSpeed) * Time.deltaTime);

        /*if (_characterController.isGrounded && _fallSpeed >= 0f)
        {
            _isGround = true;
        }*/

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
