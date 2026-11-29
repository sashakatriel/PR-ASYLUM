
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public GameController gameController;

    //[Header("Health")]
    public float health
    {
        get
        {
            return _health;
        }
        set
        {
            _health = Mathf.Clamp(value, 0, 100);
        }
    }

    [Header("Health")]
    public float fallImpactHeight = 5.75f;
    public AudioClip deathClip;
    public float deathVolume = 0.4f;
    public float deathPitch = 1.0f;
    public AudioClip[] damageClips;
    public float damageVolume = 0.4f;
    public float damagePitch = 1.0f;

    private Camera _camera = null;
    private CharacterController _characterController = null;
    private AudioSource _audioSource = null;
    [SerializeField]
    private float _health = 100;
    private int _lastDamageClipIndex = 0;

    [Header("Settings")]
    public GameObject waterFootstepEffect;

    public bool canControl = true;

    [Header("Interaction")]
    public float intaractionMaxDistance = 2.45f;
    public LayerMask interactibleMask = ~0;

    [Header("Gravity")]
    public float gravity = 17.5f;
    public float maxFallSpeed = 300.0f;
    public float landTime = 0.222f;
    //public float fallImpactSpeed = 50.0f;

    private float _fallSpeed = 0.0f;
    private float _fallStartingHeight = 0;
    private float _landTimer = 0.0f; // решает баг со звуком

    [Header("Movement")]
    public float breakingSpeed = 7.5f;
    public float movementSpeed = 60.0f;
    public float runMovementSpeedMultiplier = 1.3f;

    private Vector3 _velocity = Vector3.zero;
    private bool _isGround = true;
    private bool _isRun = false;

    [Header("Jumping")]
    public float jumpHeight = 2.0f;
    //public float jumpSpeed = 22.00f;
    public float coyoteTime = 0.5f; // время на прыжок после касания

    private float _coyoteTimer = 0.0f;

    [Header("Crouching")]
    public float crouchingHeight = 0.6f;
    public float crouchingMovementSpeedMultiplier = 0.7f;
    public float crouchingJumpHeightMultiplier = 0.7f;
    public float crouchingTransitionSpeed = 8.0f;

    private float _standingHeight;
    private Vector3 _standingCenter;
    private bool _wasCrouching = false;

    private bool _isCrouching = false;

    [Header("Ground Check")]
    public float groundCheckRadius = 0.45f;
    public float groundCheckDistance = 0.1f;
    public LayerMask groundMask = ~0;
    public LayerMask waterMask = ~0;
    public float groundCheckCooldownAfterJump = 0.12f; // длительность блокировки проверки земли после прыжка

    private float _groundCheckTimer = 0f;
    private bool _wasGrounded = true;
    //private float _previousFallSpeed = 0f;

    [Header("Camera")]
    public float maxCameraRotationX = 89.0f;
    public float minCameraRotationX = -89.0f;
    public float mouseSensitivity = 9.0f;
    public Vector3 baseCameraPosition = new Vector3(0, 0.5f, 0);
    public bool mouseLook = true;

    private float _cameraRotationX = 0;
    private Vector3 _cameraStandingPosition;
    private Vector3 _cameraCrouchingPosition;

    [Header("Camera Effects")]
    public float landingCameraOffset = -0.325f;
    public float cameraEffectSpeed = 8.0f;

    private float _cameraLandingOffset = 0f;
    private Vector3 _cameraEffectOffset;

    [Header("Footsteps")]
    public AudioClip[] jumpLandClips;
    public float jumpLandVolume = 0.4f;
    public float jumpLandPitch = 1.0f;

    public AudioClip[] jumpStartClips;
    public float jumpStartVolume = 0.4f;
    public float jumpStartPitch = 1.0f;

    public AudioClip[] footstepClips;
    public float walkStepDistance = 3.0f;
    public float walkStepVolume = 0.4f;
    public float walkStepPitch = 1.0f;

    public float runStepDistance = 3.0f;
    public float runStepVolume = 0.6f;
    public float runStepPitch = 1.0f;

    public float crouchStepDistance = 2.0f;
    public float crouchStepVolume = 0.2f;
    public float crouchStepPitch = 1.0f;

    private float _stepDistanceAccumulator = 0f;

    private int _lastJumpLandClipIndex = 0;
    private int _lastJumpStartClipIndex = 0;
    private int _lastFootstepClipIndex = 0;

    [Header("Water footsteps")]
    public AudioClip[] waterJumpLandClips;
    public float waterJumpLandVolume = 0.4f;
    public float waterJumpLandPitch = 1.0f;

    public AudioClip[] waterJumpStartClips;
    public float waterJumpStartVolume = 0.4f;
    public float waterJumpStartPitch = 1.0f;

    public AudioClip[] waterFootstepClips;
    public float waterWalkStepDistance = 3.0f;
    public float waterWalkStepVolume = 0.4f;
    public float waterWalkStepPitch = 1.0f;

    public float waterRunStepDistance = 3.0f;
    public float waterRunStepVolume = 0.6f;
    public float waterRunStepPitch = 1.0f;

    public float waterCrouchStepDistance = 2.0f;
    public float waterCrouchStepVolume = 0.2f;
    public float waterCrouchStepPitch = 1.0f;

    private int _lastWaterJumpLandClipIndex = 0;
    private int _lastWaterJumpStartClipIndex = 0;
    private int _lastWaterFootstepClipIndex = 0;

    [Header("Torch flashlight")]
    public Light flashlight = null;
    public AudioClip flashlightClip;
    public float flashlightVolume = 0.333f;
    public float flashlightPitch = 1.0f;
    private bool _flashlightIsOn = false;

    [Header("Ladder")]
    public float ladderFacingThreshold = 0.35f;
    public float ladderLookThreshold = 0.15f;
    public AudioClip[] ladderStepClips;
    public float ladderStepDistance = 0.8f;
    public float ladderStepVolume = 0.4f;
    public float ladderStepPitch = 1.0f;

    private Ladder _currentLadder = null;
    private float _ladderStepAccumulator = 0f;
    private int _lastLadderStepClipIndex = 0;

    public Camera GetMainCamera()
    {
        return _camera;
    }

    public void TakeDamage(float damage)
    {
        health -= damage;

        (gameController.uiController.inGameUiLayer as InGameUiLayer).UpdateHealth(health);
        (gameController.uiController.inGameUiLayer as InGameUiLayer).TakeDamage();

        if (health >= 1)
        {
            PlayRandomClip(damageClips, damagePitch, damageVolume, ref _lastDamageClipIndex);
        }
        else
        {
            PlayClip(deathClip, deathPitch, deathVolume, true);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Ladder")
        {
            Ladder ladder = other.GetComponent<Ladder>();

            if (ladder != null)
            {
                _currentLadder = ladder;

                _wasGrounded = true;
                _isGround = true;

                _ladderStepAccumulator = ladderStepDistance * 0.8f;
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.tag == "Ladder")
        {
            Ladder ladder = other.GetComponent<Ladder>();

            if (ladder != null && ladder == _currentLadder)
            {
                _currentLadder = null;

                if (_isGround)
                {
                    _fallStartingHeight = transform.position.y;
                }

            }
        }
    }

    void Awake()
    {
        gameController = GameObject.FindAnyObjectByType<GameController>();
    }

    void Start()
    {
        _camera = Camera.main;

        _fallStartingHeight = transform.position.y;
        _isGround = true;
        _wasGrounded = true;

        _characterController = GetComponent<CharacterController>();
        _audioSource = GetComponent<AudioSource>();

        _standingHeight = _characterController.height;
        _standingCenter = _characterController.center;

        _cameraStandingPosition = baseCameraPosition;

        _cameraCrouchingPosition = baseCameraPosition;
        _cameraCrouchingPosition.y -= _standingHeight - crouchingHeight;

        _camera.transform.position = transform.position + baseCameraPosition;
        transform.eulerAngles = new Vector3(0, gameController.gameState.spawnLookAngles.y, 0);
        _camera.transform.eulerAngles = gameController.gameState.spawnLookAngles;

        _stepDistanceAccumulator = walkStepDistance * 0.85f;

        health = gameController.gameState.health;
        _isCrouching = gameController.gameState.isCrouching;
        //(gameController.uiController.inGameUiLayer as InGameUiLayer).UpdatePoseStatusBar(!_isCrouching);
        _flashlightIsOn = gameController.gameState.torchFlashlightIsOn;
        //(gameController.uiController.inGameUiLayer as InGameUiLayer).UpdateTorchStatusBar(_flashlightIsOn);

        //_wasGrounded = true;
        //_isGround = true;

        //(gameController.uiController.inGameUiLayer as InGameUiLayer).UpdateHealth();
    }

    public bool IsRun()
    {
        return _isRun;
    }

    public bool IsCrouching()
    {
        return _isCrouching;
    }

    public bool FlashlightIsOn()
    {
        return _flashlightIsOn;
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

    /*public float GetJumpSpeedWithMultiplier()
    {
        if (_isCrouching)
        {
            return jumpSpeed * crouchingJumpSpeedMultiplier;

        }
        else
        {
            return jumpSpeed;
        }
    }*/

    public float GetJumpHeightWithMultiplier()
    {
        if (_isCrouching)
        {
            return jumpHeight * crouchingJumpHeightMultiplier;

        }
        else
        {
            return jumpHeight;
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
        float halfSegment = Mathf.Max(0f, _standingHeight * 0.5f - radius);

        Vector3 center = transform.TransformPoint(_standingCenter);

        Vector3 bottom = center - transform.up * halfSegment;
        Vector3 top = center + transform.up * halfSegment;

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

    private bool IsWaterGround()
    {
        Bounds bounds = _characterController.bounds;

        Vector3 origin = new Vector3(
            bounds.center.x,
            bounds.min.y + groundCheckDistance + 0.5f,
            bounds.center.z
        );

        return Physics.CheckSphere(
            origin,
            groundCheckDistance,
            waterMask,
            QueryTriggerInteraction.Collide
        );
    }

    private Vector3 GetWaterGroundHitPoint()
    {
        Bounds bounds = _characterController.bounds;

        Vector3 origin = new Vector3(
            bounds.center.x,
            bounds.min.y + groundCheckDistance,
            bounds.center.z
        );

        RaycastHit hit;

        if (Physics.Raycast(transform.position, Vector3.down, out hit, 1.5f, waterMask, QueryTriggerInteraction.Collide))
        {
            //Debug.Log("HIT " + hit.point.ToString());
            return hit.point;
        }

        return Vector3.zero;
    }

    void UpdateMovement()
    {
        if (UpdateLadderMovement())
            return;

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

            //_isGround = IsGround();

            /*if (_characterController.isGrounded)
            {
                _isGround = true;
            }*/

            //_isGround = _characterController.isGrounded;

            if (direction.magnitude > 0.1f)
            {
                // переключение на бег
                /*if (_isGround && Input.GetKeyDown(KeyCode.LeftShift))
                {
                    _isRun = !_isRun;
                }*/

                // бег с зажатой клавишей
                if (_isGround && Input.GetKey(KeyCode.LeftShift))
                {
                    _isRun = true;
                }
                else
                {
                    _isRun = false;
                }

                Move(direction.normalized);
            }
            /*else
            {
                _isRun = false;
            }*/

            if (/*_isGround*/  _coyoteTimer > 0.0f && Input.GetKeyDown(KeyCode.Space))
            {
                _isGround = false;
                _groundCheckTimer = groundCheckCooldownAfterJump;
                _coyoteTimer = 0.0f;

                //Push(Vector3.up * GetJumpSpeedWithMultiplier());
                // почему так?
                // импульс смешивался с вертикальной скоростью (+ гашение) + с ускорением падения
                // _fallSpeed позволяет задать именно скорость падения, а отрицательное значение дает прыжок - что ЛУЧШЕ
                // подобная формула позволяет предскауемую высоту прыжка рассчитать - что ВАЖНО 
                _fallSpeed = -Mathf.Sqrt(2f * gravity * GetJumpHeightWithMultiplier());
                PlayJumpStart();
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

        Vector3 previousPosition = transform.position;

        _characterController.Move((_velocity + Vector3.down * _fallSpeed) * Time.deltaTime);

        Vector3 movementDelta = transform.position - previousPosition;

        float horizontalDistance = new Vector2(
            movementDelta.x,
            movementDelta.z
        ).magnitude;

        /*if (_characterController.isGrounded && _fallSpeed >= 0f)
        {
            _isGround = true;
        }*/

        //_isGround = IsGround() && _velocity.y <= _fallSpeed;

        /*_groundCheckTimer -= Time.deltaTime;

        if (_groundCheckTimer <= 0f)
        {
            _isGround = IsGround();
        }*/

        if (_groundCheckTimer > 0f)
        {
            _groundCheckTimer -= Time.deltaTime;
            _isGround = false;
        }
        else
        {
            _isGround = IsGround();
        }

        if (_isGround)
        {
            _coyoteTimer = coyoteTime;

        }
        else if (_groundCheckTimer <= 0f)
        {
            _coyoteTimer -= Time.deltaTime;
        }

        if (_isGround && _landTimer < landTime)
        {
            _landTimer += Time.deltaTime;
        }


        if (!_wasGrounded && _isGround)
        {
            // только что приземлились
            _cameraLandingOffset = landingCameraOffset;
            PlayJumpLand();
            //_landTimer = 0;
        }

        if (_wasGrounded && !_isGround)
        {
            //Debug.Log("_wasGrounded && !_isGround");
            _fallStartingHeight = transform.position.y;
        }

        _wasGrounded = _isGround;

        UpdateFootsteps(horizontalDistance);
    }

    private void UpdateFootsteps(float distance)
    {
        if (!_isGround)
        {
            _stepDistanceAccumulator = 0f;
            return;
        }

        float stepDistance = _isCrouching
                 ? crouchStepDistance
                 : _isRun
                     ? runStepDistance
                     : walkStepDistance;

        // Если стоим, постепенно заполняем аккумулятор.
        if (distance < 0.001f)
        {
            _stepDistanceAccumulator = Mathf.MoveTowards(
                _stepDistanceAccumulator,
                stepDistance * 0.85f,
                stepDistance * 3.0f * Time.deltaTime
            );

            return;
        }

        _stepDistanceAccumulator += distance;

        if (_stepDistanceAccumulator >= stepDistance)
        {
            _stepDistanceAccumulator -= stepDistance;
            PlayFootstep();
        }
    }


    /* if (distance < 0.001f)
         return;

     _stepDistanceAccumulator += distance;

     float stepDistance = _isCrouching
         ? crouchStepDistance
         : _isRun
             ? runStepDistance
             : walkStepDistance;

     if (_stepDistanceAccumulator >= stepDistance)
     {
         _stepDistanceAccumulator -= stepDistance;
         PlayFootstep();
     }
 }*/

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

        if (_wasCrouching != _isCrouching)
        {
            _wasCrouching = _isCrouching;
            (gameController.uiController.inGameUiLayer as InGameUiLayer).UpdatePoseStatusBar(!_isCrouching);
        }
        /*Vector3 targetCameraPosition = _isCrouching
            ? _cameraCrouchingPosition
            : _cameraStandingPosition;

        _camera.transform.localPosition = Vector3.Lerp(
            _camera.transform.localPosition,
            targetCameraPosition,
            crouchingTransitionSpeed * Time.deltaTime
        );*/
    }

    void UpdateCameraEffects()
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

        /*float targetJumpOffset = _isGround
            ? 0f
            : -Mathf.Sign(_fallSpeed) * jumpCameraOffset;

        _cameraJumpOffset = Mathf.Lerp(
            _cameraJumpOffset,
            targetJumpOffset,
            cameraEffectSpeed * Time.deltaTime
        );*/

        // приземление
        _cameraLandingOffset = Mathf.Lerp(
            _cameraLandingOffset,
            0f,
            cameraEffectSpeed * Time.deltaTime
        );

        _cameraEffectOffset = Vector3.up * _cameraLandingOffset;

        UpdateCameraPosition();
    }

    void UpdateCameraPosition()
    {
        Vector3 targetPosition = _isCrouching
            ? _cameraCrouchingPosition
            : _cameraStandingPosition;

        targetPosition += _cameraEffectOffset;

        _camera.transform.position = Vector3.Lerp(
            _camera.transform.position,
            transform.position + targetPosition,
            crouchingTransitionSpeed * Time.deltaTime
        );
    }

    void UpdateCameraRotation()
    {
        if (mouseLook)
        {
            transform.eulerAngles += Vector3.up * Input.GetAxis("Mouse X") * mouseSensitivity;
            _cameraRotationX = Mathf.Clamp(_cameraRotationX - Input.GetAxis("Mouse Y") * mouseSensitivity, minCameraRotationX, maxCameraRotationX);
            _camera.transform.eulerAngles = new Vector3(_cameraRotationX, transform.eulerAngles.y, 0);
        }
    }

    void CreateWaterFootstepEffect()
    {
        if (!waterFootstepEffect) return;

        /* Bounds bounds = _characterController.bounds;

         Vector3 origin = new Vector3(
             bounds.center.x,
             bounds.min.y + groundCheckDistance,
             bounds.center.z
         );*/

        var go = GameObject.Instantiate(waterFootstepEffect);

        go.transform.position = GetWaterGroundHitPoint();//origin;
    }

    private void PlayFootstep()
    {

        bool isWaterGround = IsWaterGround();

        if (isWaterGround)
        {
            CreateWaterFootstepEffect();
        }

        float pitch = isWaterGround ? waterWalkStepPitch : walkStepPitch;
        if (_isCrouching)
        {
            pitch = isWaterGround ? waterCrouchStepPitch : crouchStepPitch;
        }
        else if (_isRun)
        {
            pitch = isWaterGround ? waterRunStepPitch : runStepPitch;
        }

        float volume = isWaterGround ? waterWalkStepVolume : walkStepVolume;
        if (_isCrouching)
        {
            volume = isWaterGround ? waterCrouchStepVolume : crouchStepVolume;
        }
        else if (_isRun)
        {
            volume = isWaterGround ? waterRunStepVolume : runStepVolume;
        }

        if (isWaterGround)
            PlayRandomClip(waterFootstepClips, pitch, volume, ref _lastWaterFootstepClipIndex);
        else
            PlayRandomClip(footstepClips, pitch, volume, ref _lastFootstepClipIndex);
    }

    private void PlayJumpLand()
    {
        bool isWaterGround = IsWaterGround();

        if (isWaterGround)
        {
            CreateWaterFootstepEffect();
        }
        else
        {
            //if (_fallSpeed >= fallImpactSpeed)

            float fallHeight = _fallStartingHeight - transform.position.y;
            //Debug.Log(fallHeight);

            if (fallHeight >= fallImpactHeight)
            {
                float damage = 25;
                damage = Random.Range(damage * 0.7f, damage * 1.3f);
                TakeDamage(damage);
            }
        }

        float pitch = isWaterGround ? waterJumpLandPitch : jumpLandPitch;
        float volume = isWaterGround ? waterJumpLandVolume : jumpLandVolume;

        if (_landTimer >= landTime)
        {
            _landTimer = 0;
            if (isWaterGround)
                PlayRandomClip(waterJumpLandClips, pitch, volume, ref _lastWaterJumpLandClipIndex);
            else
                PlayRandomClip(jumpLandClips, pitch, volume, ref _lastJumpLandClipIndex);
        }
    }

    private void PlayJumpStart()
    {
        bool isWaterGround = IsWaterGround();

        if (isWaterGround)
        {
            CreateWaterFootstepEffect();
        }

        float pitch = isWaterGround ? waterJumpStartPitch : jumpStartPitch;
        float volume = isWaterGround ? waterJumpStartVolume : jumpStartVolume;

        if (isWaterGround)
            PlayRandomClip(waterJumpStartClips, pitch, volume, ref _lastWaterJumpStartClipIndex);
        else
            PlayRandomClip(jumpStartClips, pitch, volume, ref _lastJumpStartClipIndex);
    }

    private void PlayRandomClip(AudioClip[] clips, float pitch, float volume, ref int lastIndex, bool important = false)
    {
        if (!canControl && !important) return;

        if (_audioSource == null || clips == null ||
           clips.Length == 0)
            return;

        AudioClip clip = clips[
            CustomRandom.Range(0, clips.Length, ref lastIndex)
        ];

        if (clip != null)
        {
            _audioSource.pitch = pitch;
            _audioSource.volume = volume;
            _audioSource.PlayOneShot(clip);
        }
    }

    private void PlayClip(AudioClip clip, float pitch, float volume, bool important = false)
    {
        if (!canControl && !important) return;

        if (_audioSource == null || clip == null)
            return;

        if (clip != null)
        {
            _audioSource.pitch = pitch;
            _audioSource.volume = volume;
            _audioSource.PlayOneShot(clip);
        }
    }

    public void ToggleTorch()
    {
        if (gameController.gameState.hasTorch)
        {

            _flashlightIsOn = !_flashlightIsOn;
            (gameController.uiController.inGameUiLayer as InGameUiLayer).UpdateTorchStatusBar(_flashlightIsOn);


            _audioSource.pitch = flashlightPitch;
            _audioSource.volume = flashlightVolume;
            _audioSource.PlayOneShot(flashlightClip);
        }
    }

    void UpdateTorch()
    {
        //if (gameController.gameState.hasTorch)
        // {
        if (Input.GetKeyDown(KeyCode.F) && canControl)
        {
            ToggleTorch();
        }
        // }

        flashlight.transform.position = _camera.transform.position;
        flashlight.transform.rotation = _camera.transform.rotation;
        flashlight.enabled = _flashlightIsOn;
    }

    private bool UpdateLadderMovement()
    {
        if (!canControl) return false;

        if (_currentLadder == null)
            return false;

        Vector3 lookDirection = _camera.transform.forward;
        Vector3 ladderDirection = -_currentLadder.GetFacingDirection();

        lookDirection.y = 0f;
        ladderDirection.y = 0f;

        lookDirection.Normalize();
        ladderDirection.Normalize();

        /*float facingDot = Vector3.Dot(
            lookDirection,
            ladderDirection
        );

        if (facingDot < ladderFacingThreshold)
            return false;*/

        // Ввод игрока
        float forwardInput = 0f;
        float sideInput = 0f;

        if (Input.GetKey(KeyCode.W))
            forwardInput += 1f;

        if (Input.GetKey(KeyCode.S))
            forwardInput -= 1f;

        if (Input.GetKey(KeyCode.D))
            sideInput += 1f;

        if (Input.GetKey(KeyCode.A))
            sideInput -= 1f;

        // Направление взгляда по вертикали
        float lookVertical = _camera.transform.forward.y;

        float climbDirection = 0f;

        if (Mathf.Abs(lookVertical) >= ladderLookThreshold)
        {
            climbDirection = Mathf.Sign(lookVertical);
        }

        // Подъём / спуск
        float verticalMovement = forwardInput * climbDirection;

        // Горизонтальное движение
        /*Vector3 horizontalMovement =
            transform.forward * forwardInput * (1f - Mathf.Abs(climbDirection)) +
            transform.right * sideInput;*/

        Vector3 horizontalMovement =
            _camera.transform.forward * forwardInput +
            transform.right * sideInput;

        // Скорость
        Vector3 movement =
            Vector3.up * verticalMovement +
            horizontalMovement;

        movement = Vector3.ClampMagnitude(movement, 1f);

        _velocity = Vector3.zero;
        _fallSpeed = 0f;
        _coyoteTimer = 0f;
        _isRun = false;

        Vector3 previousPosition = transform.position;

        _characterController.Move(
            movement * _currentLadder.climbSpeed * Time.deltaTime
        );

        float verticalDistance = transform.position.y - previousPosition.y;

        UpdateLadderFootsteps(verticalDistance);

        return true;
    }

    private void UpdateLadderFootsteps(float verticalDistance)
    {
        if (Mathf.Abs(verticalDistance) < 0.001f)
        {
            _ladderStepAccumulator = 0f;
            return;
        }

        _ladderStepAccumulator += Mathf.Abs(verticalDistance);

        if (_ladderStepAccumulator >= ladderStepDistance)
        {
            _ladderStepAccumulator -= ladderStepDistance;

            PlayRandomClip(
                ladderStepClips,
                ladderStepPitch,
                ladderStepVolume,
                ref _lastLadderStepClipIndex
            );
        }
    }

    void UpdateInteracion()
    {
        var inGameUiLayer = (gameController.uiController.inGameUiLayer as InGameUiLayer);

        if (canControl)
        {
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                (gameController.uiController.inGameUiLayer as InGameUiLayer).ShowDialog("TAB нажата, невероятно!");
            }

            RaycastHit hit;
            if (Physics.Raycast(_camera.transform.position, _camera.transform.forward, out hit, intaractionMaxDistance, interactibleMask, QueryTriggerInteraction.Collide))
            {
                var interactibleObject = hit.collider.GetComponent<IBaseInteractibleObject>();
                if (interactibleObject && interactibleObject.enabled)
                {
                    inGameUiLayer.UpdateActionStatusBar(interactibleObject.ActionToString(), true);

                    if (Input.GetKeyDown(KeyCode.E))
                    {
                        interactibleObject.Use();
                    }

                    return;
                }
            }
        }
        //Debug.Log("!");
        inGameUiLayer.UpdateActionStatusBar();
    }

    /*public void SwitchWeapon()
    {
        
    }*/

    void Update()
    {
        UpdateMovement();

        //_camera.transform.position = transform.position + baseCameraPosition;

        UpdateCrouching();
        UpdateCameraRotation();
        UpdateCameraEffects();
        UpdateTorch();

        UpdateInteracion();

    }
}
