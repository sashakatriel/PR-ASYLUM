using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private Camera _camera = null;
    private CharacterController _characterController = null;

    public bool canControl = true;

    [Header("Gravity")]
    public float gravity = 17.5f;
    public float maxFallSpeed = 300.0f;

    private float _fallSpeed = 0.0f;

    [Header("Movement")]
    public float breakingSpeed = 7.5f;
    public float movementSpeed = 60.0f;
    public float runMovementSpeedMultiplier = 1.3f;

    private Vector3 _velocity = Vector3.zero;
    private bool _isGround = false;
    private bool _isRun = false;

    [Header("Jumping")]
    public float jumpSpeed = 22.00f;

    [Header("Crouching")]
    public float crouchingHeight = 0.6f;
    public float crouchingMovementSpeedMultiplier = 0.7f;
    public float crouchingJumpSpeedMultiplier = 0.7f;
    public float crouchingTransitionSpeed = 8.0f;

    private float _standingHeight;
    private Vector3 _standingCenter;

    private bool _isCrouching = false;

    [Header("Ground Check")]
    public float groundCheckRadius = 0.45f;
    public float groundCheckDistance = 0.1f;
    public LayerMask groundMask = ~0;

    [Header("Camera")]
    public float maxCameraRotationX = 89.0f;
    public float minCameraRotationX = -89.0f;
    public float mouseSensitivity = 9.0f;
    public Vector3 baseCameraPosition = new Vector3(0, 0.5f, 0);
    public bool mouseLook = true;

    private float _cameraRotationX = 0;
    private Vector3 _cameraStandingPosition;
    private Vector3 _cameraCrouchingPosition;

    void Start()
    {
        _camera = Camera.main;
        _characterController = GetComponent<CharacterController>();

        _standingHeight = _characterController.height;
        _standingCenter = _characterController.center;

        _cameraStandingPosition = baseCameraPosition;

        _cameraCrouchingPosition = baseCameraPosition;
        _cameraCrouchingPosition.y -= _standingHeight - crouchingHeight;

        _camera.transform.localPosition = baseCameraPosition;
    }

    public bool IsRun()
    {
        return _isRun;
    }

    public bool IsCrouching()
    {
        return _isCrouching;
    }

    public float GetMovementSpeedWithMultiplier()
    {
        if (_isCrouching)
        {
            return movementSpeed * crouchingMovementSpeedMultiplier;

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
        if (_isCrouching)
        {
            return jumpSpeed * crouchingJumpSpeedMultiplier;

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

    private bool CanStandUp()
    {
        float radius = _characterController.radius;
        float height = _standingHeight;

        Vector3 center = transform.TransformPoint(_standingCenter);

        Vector3 bottom = center + Vector3.up * radius;
        Vector3 top = center + Vector3.up * (height - radius);

        return !Physics.CheckCapsule(
            bottom,
            top,
            radius * 0.95f,
            groundMask,
            QueryTriggerInteraction.Ignore
        );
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
        if (Input.GetKey(KeyCode.LeftControl))
        {
            _isCrouching = true;
        }
        else
        {
            if (CanStandUp() && _isCrouching && _isGround)
            {
                _isCrouching = false;
            }
        }

        if (canControl)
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

    void UpdateCrouching()
    {
        float targetHeight = _isCrouching ? crouchingHeight : _standingHeight;

        float currentHeight = Mathf.Lerp(
            _characterController.height,
            targetHeight,
            crouchingTransitionSpeed * Time.deltaTime
        );

        _characterController.height = currentHeight;

        Vector3 targetCenter = _standingCenter;
        targetCenter.y -= (_standingHeight - currentHeight) * 0.5f;

        _characterController.center = targetCenter;

        Vector3 targetCameraPosition = _isCrouching
            ? _cameraCrouchingPosition
            : _cameraStandingPosition;

        _camera.transform.localPosition = Vector3.Lerp(
            _camera.transform.localPosition,
            targetCameraPosition,
            crouchingTransitionSpeed * Time.deltaTime
        );
    }

    void UpdateCamera()
    {
        if (mouseLook)
        {
            transform.eulerAngles += Vector3.up * Input.GetAxis("Mouse X") * mouseSensitivity;
            _cameraRotationX = Mathf.Clamp(_cameraRotationX - Input.GetAxis("Mouse Y") * mouseSensitivity, minCameraRotationX, maxCameraRotationX);
            _camera.transform.localEulerAngles = new Vector3(_cameraRotationX, 0, 0);
        }
    }

    void Update()
    {
        UpdateMovement();
        UpdateCrouching();
        UpdateCamera();
    }
}
