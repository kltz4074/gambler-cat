using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    #region Variables

    #region SerializeFields
    [Header("Features")]
    [SerializeField] public bool canWalk = true;
    [SerializeField] public bool canSprint = true;
    [SerializeField] public bool canCrouch = true;
    [SerializeField] public bool canJump = true;
    [SerializeField] public bool canLook = true;

    [Header("Movement")]
    [SerializeField, ShowIf(nameof(canWalk))] private float moveSpeed = 5f;
    [SerializeField, ShowIf(nameof(canSprint))] private float sprintSpeed = 8f;
    [SerializeField, ShowIf(nameof(canCrouch))] private float crouchSpeed = 2.5f;

    [Header("Acceleration")]
    [SerializeField] private float acceleration = 35f;
    [SerializeField] private float deceleration = 25f;
    [SerializeField] private float airControlMultiplier = 0.4f;

    [Header("Jump")]
    [SerializeField, ShowIf(nameof(canJump))] private float jumpForce = 5f;
    [SerializeField, ShowIf(nameof(canJump))] private float jumpCooldown = 0.2f;
    [SerializeField, ShowIf(nameof(canJump))] private float coyoteTime = 0.15f;

    [Header("Ground Check")]
    [SerializeField] private float groundCheckDistance = 0.2f;
    [SerializeField] private LayerMask groundLayer = ~0;

    [Header("Crouch")]
    [SerializeField, ShowIf(nameof(canCrouch))] private float crouchHeight = 1f;
    [SerializeField, ShowIf(nameof(canCrouch))] private float crouchSmoothSpeed = 12f;
    [SerializeField] private LayerMask standUpLayer = ~0;

    [Header("Camera")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float gamepadSensitivity = 120f;
    [SerializeField] private float xClamp = 85f;
    [SerializeField] private bool smoothCamera = true;
    [SerializeField, ShowIf(nameof(smoothCamera))] private float horizontalSmoothSpeed = 15f;
    [SerializeField, ShowIf(nameof(smoothCamera))] private float verticalSmoothSpeed = 15f;

    [Header("Lean")]
    [SerializeField] private float maxLeanAngle = 8f;
    [SerializeField] private float leanSmoothSpeed = 8f;

    [Header("Camera Tilt")]
    [SerializeField] private float movementTiltAmount = 3f;
    [SerializeField] private float movementTiltSmooth = 6f;

    [Header("FOV")]
    [SerializeField] private float normalFOV = 60f;
    [SerializeField, ShowIf(nameof(canSprint))] private float sprintFOV = 70f;
    [SerializeField, ShowIf(nameof(canCrouch))] private float crouchFOV = 50f;
    [SerializeField] private float fovSmooth = 5f;

    [Header("Input")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField, ShowIf(nameof(canJump))] private InputActionReference jumpAction;
    [SerializeField, ShowIf(nameof(canSprint))] private InputActionReference sprintAction;
    [SerializeField, ShowIf(nameof(canCrouch))] private InputActionReference crouchAction;
    
    [Header("Stamina")]
    [SerializeField] public bool useStamina = true;
    [SerializeField] private StaminaManager staminaManager;

    [Header("Vignette")]
    [SerializeField] private Volume volume;
    [SerializeField] private float crouchingVignetteIntensity = 0.4f;
    [SerializeField] private float vignetteSmoothSpeed = 5f;
    
    [Header("Audio")]
    [SerializeField] private AudioSource audioSourceFootsteps;

    [Header("Health")] 
    [SerializeField] private GameObject damagedScreen = null;
    [SerializeField] private float damagedScreenTime = 0.5f;
    [SerializeField] private float shakeStrengthOnDamage = 0.5f;
    [SerializeField] private float shakeDurationOnDamage = 0.5f;
    #endregion

    #region Private variables
    private Rigidbody rb;
    private CapsuleCollider capsule;
    private Animator animator;
    private PlayerInput playerInput;

    private Vector2 currentMoveInput;
    private Vector2 currentLookInput;

    private bool isGrounded;
    private bool isSprinting;
    private bool isCrouching;

    private Vignette vignette;

    private float currentSpeed;
    private float xRotation;
    private float yRotation;

    private float lastJumpTime;
    private float lastGroundedTime;

    private float standingHeight;
    private Vector3 standingCenter;
    private float targetCapsuleHeight;
    private Vector3 targetCapsuleCenter;

    private float currentLean;
    private float currentTilt;
    private float currentVignetteIntensity;
    private bool staminaEmptyBlinkPlayed;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int GroundedHash = Animator.StringToHash("isGrounded");
    private static readonly int CrouchingHash = Animator.StringToHash("isCrouching");
    private static readonly int JumpHash = Animator.StringToHash("Jump");

    private float smoothTiltVelocity;
    private float currentAnimSpeed = 0f;

    private readonly Collider[] crouchCheckBuffer = new Collider[4];
    
    private HealthManager healthManager = null;

    #endregion
    #endregion

    #region Unity Functions
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
        animator = GetComponent<Animator>();
        playerInput = GetComponent<PlayerInput>();

        rb.freezeRotation = true;

        if (playerCamera == null)
            playerCamera = Camera.main;

        if (staminaManager == null)
            staminaManager = GetComponent<StaminaManager>();

        if (volume != null && volume.profile != null)
        {
            volume.profile.TryGet(out vignette);
        }
        
        healthManager = GetComponent<HealthManager>();
        healthManager.OnDamaged += HealthManager_OnDamaged;
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yRotation = transform.eulerAngles.y;
        if (playerCamera != null)
        {
            xRotation = Mathf.DeltaAngle(
                0f,
                playerCamera.transform.localEulerAngles.x
            );
        }

        standingHeight = capsule.height;
        standingCenter = capsule.center;

        targetCapsuleHeight = standingHeight;
        targetCapsuleCenter = standingCenter;

        currentSpeed = moveSpeed;
        currentVignetteIntensity = 0f;
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        lookAction.action.Enable();

        if (canJump)
        {
            jumpAction.action.Enable();
            jumpAction.action.performed += OnJump;
        }

        if (canSprint) sprintAction.action.Enable();
        if (canCrouch) crouchAction.action.Enable();
    }

    private void OnDisable()
    {
        if (canJump)
            jumpAction.action.performed -= OnJump;
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        currentMoveInput = moveAction.action.ReadValue<Vector2>();
        currentLookInput = lookAction.action.ReadValue<Vector2>();

        GroundCheck();
        HandleCrouch();
        UpdateVignette();
        UpdateMovementState();
        UpdateAnimator();
        UpdateAudio();
        CameraLook();
        UpdateCameraTilt();
        UpdateFOV();
        RegenerateStamina();
    }

    private void FixedUpdate()
    {
        currentMoveInput = moveAction.action.ReadValue<Vector2>();
        HandleMovement();
    }
    #endregion

    #region InputSystem
    private void OnJump(InputAction.CallbackContext context)
    {
        if (Time.timeScale > 0f)
            Jump();
    }
    #endregion

    #region Movement
    private void UpdateMovementState()
    {
        if (!canWalk)
            return;
        
        bool moving = currentMoveInput.sqrMagnitude > 0.01f;
        bool sprintPressed = sprintAction != null && sprintAction.action.IsPressed();

        isSprinting = sprintPressed && moving && !isCrouching && isGrounded &&
                      staminaManager != null && staminaManager.CurrentStamina > staminaManager.minStamina && canSprint;

        if (isCrouching)
            currentSpeed = crouchSpeed;
        else if (isSprinting)
            currentSpeed = sprintSpeed;
        else
            currentSpeed = moveSpeed;
    }

    private void HandleMovement()
    {
        if (playerCamera == null || !canWalk) return;

        Transform camTransform = playerCamera.transform;
        Vector3 forward = Vector3.ProjectOnPlane(camTransform.forward, Vector3.up).normalized;
        Vector3 right = camTransform.right;
        right.y = 0f;
        right.Normalize();

        Vector3 moveDirection = (forward * currentMoveInput.y + right * currentMoveInput.x).normalized;

        float control = isGrounded ? 1f : airControlMultiplier;
        Vector3 targetVelocity = moveDirection * (currentSpeed * control);

        Vector3 velocity = rb.linearVelocity;
        Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);
        Vector3 targetHorizontal = new Vector3(targetVelocity.x, 0f, targetVelocity.z);

        float accel = moveDirection.sqrMagnitude > 0.01f ? acceleration : deceleration;
        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetHorizontal, accel * Time.fixedDeltaTime);

        rb.linearVelocity = new Vector3(horizontalVelocity.x, velocity.y, horizontalVelocity.z);
    }

    private void Jump()
    {
        if (staminaManager == null || !canJump) return;

        bool playerCanJump = Time.time < lastGroundedTime + coyoteTime;
        if (!staminaManager.CanUseStamina(staminaManager.JumpStaminaCost))
        {
            staminaManager.staminaUI.BlinkColor(Color.red, 0.3f);
            playerCanJump = false;
        }

        if (!playerCanJump || Time.time < lastJumpTime + jumpCooldown) return;

        lastJumpTime = Time.time;

        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;
        rb.linearVelocity = velocity;

        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

        staminaManager.SetStamina(staminaManager.CurrentStamina - staminaManager.JumpStaminaCost);

        animator.ResetTrigger(JumpHash);
        animator.SetTrigger(JumpHash);

        isGrounded = false;
    }

    private void GroundCheck()
    {
        Vector3 origin = transform.position + Vector3.up * 0.1f;
        float rayLength = (capsule.height * 0.5f) + groundCheckDistance;

        isGrounded = Physics.SphereCast(origin, capsule.radius * 0.9f, Vector3.down, out _, rayLength, groundLayer, QueryTriggerInteraction.Ignore);

        if (isGrounded)
            lastGroundedTime = Time.time;
    }

    private void HandleCrouch()
    {
        if (!canCrouch)
            return;

        bool crouchPressed = crouchAction != null &&
                             crouchAction.action.IsPressed();

        if (crouchPressed)
        {
            isCrouching = true;
        }
        else if (isCrouching && CanStandUp())
        {
            isCrouching = false;
        }

        targetCapsuleHeight = isCrouching
            ? crouchHeight
            : standingHeight;

        capsule.height = Mathf.Lerp(
            capsule.height,
            targetCapsuleHeight,
            Time.deltaTime * crouchSmoothSpeed
        );

        // Keep the bottom of the collider in the same position
        capsule.center = standingCenter + Vector3.up *
            ((capsule.height - standingHeight) * 0.5f);
    }

    private bool CanStandUp()
    {
        float radius = capsule.radius * 0.95f;

        Vector3 currentTop = transform.TransformPoint(
            capsule.center + Vector3.up *
            (capsule.height * 0.5f - capsule.radius)
        );

        Vector3 standingTop = transform.TransformPoint(
            standingCenter + Vector3.up *
            (standingHeight * 0.5f - capsule.radius)
        );

        Collider[] hits = Physics.OverlapCapsule(
            currentTop,
            standingTop,
            radius,
            standUpLayer,
            QueryTriggerInteraction.Ignore
        );

        foreach (Collider hit in hits)
        {
            // Ignore player's own colliders
            if (hit.attachedRigidbody == rb ||
                hit.transform.IsChildOf(transform))
                continue;

            return false;
        }

        return true;
    }
    private void UpdateAnimator()
    {
        bool moving = currentMoveInput.sqrMagnitude > 0.01f;
        float targetSpeed = 0f;

        if (moving)
        {
            if (isCrouching) targetSpeed = 0.3f;
            else if (isSprinting) targetSpeed = 1f;
            else targetSpeed = 0.5f;
        }

        currentAnimSpeed = Mathf.Lerp(currentAnimSpeed, targetSpeed, Time.deltaTime * 15f);
        if (!moving && currentAnimSpeed < 0.01f || !canWalk) currentAnimSpeed = 0f;

        animator.SetFloat(SpeedHash, currentAnimSpeed);
        animator.SetBool(GroundedHash, isGrounded);
        animator.SetBool(CrouchingHash, isCrouching);
    }

    public void ResetMovement()
    {
        StopMovement();
        isSprinting = false;
        isCrouching = false;
        currentSpeed = moveSpeed;
    }

    public void StopMovement()
    {
        currentMoveInput = Vector2.zero;
        currentLookInput = Vector2.zero;
        rb.linearVelocity = Vector3.zero;
    }

    private void UpdateAudio()
    {
        bool isMoving = currentMoveInput.sqrMagnitude > 0.01f;
        if (canWalk && isMoving)
        {
            if (audioSourceFootsteps.isPlaying)
                return;
            
            audioSourceFootsteps.Play();
        }
        else
        {
            if (!audioSourceFootsteps.isPlaying) 
                return;
            
            audioSourceFootsteps.Stop();
        }
    }

    #endregion

    #region Camera
    private void CameraLook()
    {
        if (!canLook) return;
        bool mouseScheme = playerInput.currentControlScheme != null && playerInput.currentControlScheme.Contains("Mouse");

        float sensitivity = mouseScheme ? mouseSensitivity : gamepadSensitivity * Time.deltaTime;
        Vector2 finalLook = currentLookInput * sensitivity;

        yRotation += finalLook.x;
        xRotation -= finalLook.y;
        xRotation = Mathf.Clamp(xRotation, -xClamp, xClamp);

        Quaternion bodyRotation = Quaternion.Euler(0f, yRotation, 0f);
        transform.rotation = smoothCamera ? Quaternion.Lerp(transform.rotation, bodyRotation, Time.deltaTime * horizontalSmoothSpeed) : bodyRotation;

        float targetLean = -currentMoveInput.x * maxLeanAngle;
        currentLean = Mathf.Lerp(currentLean, targetLean, Time.deltaTime * leanSmoothSpeed);

        Quaternion cameraRotation = Quaternion.Euler(xRotation, 0f, currentLean + currentTilt);

        Transform camTransform = playerCamera.transform;
        camTransform.localRotation = smoothCamera ? Quaternion.Slerp(camTransform.localRotation, cameraRotation, Time.deltaTime * verticalSmoothSpeed) : cameraRotation;

        Vector3 targetCamPos = capsule.center + Vector3.up * (capsule.height * 0.5f - 0.1f);
        camTransform.localPosition = Vector3.Lerp(camTransform.localPosition, targetCamPos, Time.deltaTime * crouchSmoothSpeed);
    }

    private void UpdateCameraTilt()
    {
        Vector3 velocity = rb.linearVelocity;
        float speedSqr = (velocity.x * velocity.x) + (velocity.z * velocity.z);

        if (speedSqr < 0.0025f) 
        {
            smoothTiltVelocity = Mathf.Lerp(smoothTiltVelocity, 0f, Time.deltaTime * movementTiltSmooth * 2f);
        }
        else
        {
            float target = -velocity.x * movementTiltAmount * 0.1f;
            smoothTiltVelocity = Mathf.Lerp(smoothTiltVelocity, target, Time.deltaTime * movementTiltSmooth);
        }

        currentTilt = smoothTiltVelocity;
    }

    private void UpdateFOV()
    {
        float targetFOV = isSprinting ? sprintFOV : (isCrouching ? crouchFOV : normalFOV);
        playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFOV, Time.deltaTime * fovSmooth);
    }

    private void UpdateVignette()
    {
        if (vignette == null) return;

        float targetIntensity = (isCrouching && !isSprinting) ? crouchingVignetteIntensity : 0f;
        currentVignetteIntensity = Mathf.Lerp(currentVignetteIntensity, targetIntensity, Time.deltaTime * vignetteSmoothSpeed);
        vignette.intensity.value = currentVignetteIntensity;
    }
    #endregion

    #region Stamina
    private void RegenerateStamina()
    {
        if (staminaManager == null) return;

        float currentStamina = staminaManager.CurrentStamina;

        if (isSprinting && currentStamina > staminaManager.minStamina)
        {
            if (!staminaManager.CanUseStamina(staminaManager.RunningStaminaCost))
            {
                if (!staminaEmptyBlinkPlayed)
                {
                    staminaEmptyBlinkPlayed = true;
                    staminaManager.staminaUI.BlinkColor(Color.red, 0.2f);
                }
            }
            else
            {
                staminaEmptyBlinkPlayed = false;
                staminaManager.SetStamina(currentStamina - staminaManager.RunningStaminaCost * Time.deltaTime);
            }
        }
        else if (currentStamina < staminaManager.maxStamina)
        {
            float regenAmount = isCrouching ? staminaManager.CrouchingStaminaRegenerationAmount : staminaManager.StaminaRegenerationAmount;
            staminaManager.SetStamina(currentStamina + regenAmount * Time.deltaTime);
        }
    }
    #endregion
    
    private void HealthManager_OnDamaged(float arg1, float arg2)
    {
        GlobalCameraShake.Shake(shakeStrengthOnDamage, shakeDurationOnDamage);
        StartCoroutine(DisplayDamagedScreen());
    }

    private IEnumerator DisplayDamagedScreen()
    {
        damagedScreen.SetActive(true);
        yield return new WaitForSeconds(damagedScreenTime);
        damagedScreen.SetActive(false);
    }
}
