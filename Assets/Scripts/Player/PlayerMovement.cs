using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerMovement : MonoBehaviour, IStunnable
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float sprintSpeed = 13f;
    [SerializeField] private float rotationSpeed = 720f;
    
    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 25f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;
    
    [Header("References")]
    [SerializeField] private Transform modelTransform; 
    [SerializeField] private PlayerProceduralAnim animScript;
    [SerializeField] private LayerMask aimLayers = ~0;
    
    private Rigidbody rb;
    private Vector3 moveDirection;
    private Vector3 lastMoveDirection = Vector3.forward;
    private Vector3 aimDirection = Vector3.forward;
    private Vector3 aimDirection3D = Vector3.forward;
    
    private bool isDashing = false;
    private float dashTimeRemaining;
    private float dashCooldownRemaining;

    // Stun state
    private float stunTimeRemaining;
    private bool inputLocked;
    private Renderer stunRenderer;
    private Color stunOriginalColor;

    public bool IsStunned => stunTimeRemaining > 0f || isStunnedLegacy;
    private bool isStunnedLegacy;
    private float externalSpeedMultiplier = 1f; // coroutine flag kept for anim hook

    private PlayerInputProvider inputProvider;
    private InputAction moveAction;
    private InputAction dashAction;
    private bool dashHandlerRegistered;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        inputProvider = GetComponent<PlayerInputProvider>();
        if (inputProvider == null)
            inputProvider = gameObject.AddComponent<PlayerInputProvider>();

        moveAction = inputProvider.MoveAction;
        dashAction = inputProvider.DashAction;
        
        if (modelTransform == null) modelTransform = transform;
        if (animScript == null) animScript = GetComponent<PlayerProceduralAnim>();

        stunRenderer = modelTransform.GetComponentInChildren<Renderer>();
        if (stunRenderer != null)
            stunOriginalColor = stunRenderer.material.color;
    }

    public void SetModelTransform(Transform model)
    {
        modelTransform = model;
        stunRenderer = modelTransform.GetComponentInChildren<Renderer>();
        if (stunRenderer != null)
            stunOriginalColor = stunRenderer.material.color;
    }

    private void OnEnable()
    {
        CacheInputActions();
        RegisterDashHandler();
    }

    private void CacheInputActions()
    {
        if (inputProvider == null)
            inputProvider = GetComponent<PlayerInputProvider>();

        if (inputProvider == null) return;

        moveAction = inputProvider.MoveAction;
        dashAction = inputProvider.DashAction;
    }

    private void OnDisable()
    {
        UnregisterDashHandler();
    }

    private void RegisterDashHandler()
    {
        if (dashHandlerRegistered || dashAction == null) return;
        dashAction.performed += OnDashPerformed;
        dashHandlerRegistered = true;
    }

    private void UnregisterDashHandler()
    {
        if (!dashHandlerRegistered || dashAction == null) return;
        dashAction.performed -= OnDashPerformed;
        dashHandlerRegistered = false;
    }

    private void OnDashPerformed(InputAction.CallbackContext context)
    {
        // Block dash if stunned
        if (IsStunned || inputLocked) return;

        if (!isDashing && dashCooldownRemaining <= 0)
        {
            StartDash();
        }
    }

    void Update()
    {
        // Cooldowns still tick down while stunned
        if (dashCooldownRemaining > 0) dashCooldownRemaining -= Time.deltaTime;
        
        if (isDashing)
        {
            dashTimeRemaining -= Time.deltaTime;
            if (dashTimeRemaining <= 0) isDashing = false;
        }

        // Block aim and movement while dialogue, codex, game over, intro, or stun.
        if (IsStunned || inputLocked || !GameplayStateManager.CanControlPlayer())
        {
            moveDirection = Vector3.zero;
            if (animScript != null)
                animScript.HandleRunAnimation(false, Vector3.zero, false, false);
            return;
        }

        UpdateAimDirection();

        if (moveAction == null) return;
        Vector2 moveInput = moveAction.ReadValue<Vector2>();

        if (Camera.main != null)
        {
            Vector3 cameraForward = Camera.main.transform.forward;
            Vector3 cameraRight = Camera.main.transform.right;
            cameraForward.y = 0;
            cameraRight.y = 0;
            cameraForward.Normalize();
            cameraRight.Normalize();
            moveDirection = cameraForward * moveInput.y + cameraRight * moveInput.x;
        }
        else
        {
            moveDirection = new Vector3(moveInput.x, 0, moveInput.y);
        }
        
        if (moveDirection.magnitude > 0.1f && !isDashing)
            lastMoveDirection = moveDirection;

        Vector3 lookDirection = aimDirection.sqrMagnitude > 0.01f ? aimDirection : lastMoveDirection;
        bool lockFacing = animScript != null && animScript.IsDoingAction;
        if (!lockFacing && lookDirection.sqrMagnitude > 0.01f && !isDashing)
        {
            float targetYaw = Quaternion.LookRotation(lookDirection).eulerAngles.y;
            Quaternion targetRotation = Quaternion.Euler(0f, targetYaw, 0f);
            modelTransform.rotation = Quaternion.RotateTowards(
                modelTransform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (animScript != null)
        {
            bool isMoving = moveDirection.magnitude > 0.1f;
            bool isSprinting = IsSprinting();
            animScript.HandleRunAnimation(isMoving, rb.linearVelocity, isSprinting, isDashing);
        }
    }

    private bool IsSprinting()
    {
        if (Keyboard.current == null) return false;
        return (Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed)
            && !isDashing && moveDirection.sqrMagnitude > 0.01f;
    }

    void FixedUpdate()
    {
        if (IsStunned || inputLocked || !GameplayStateManager.CanControlPlayer())
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
            return;
        }

        if (isDashing)
        {
            rb.linearVelocity = new Vector3(lastMoveDirection.x * dashSpeed, 0f, lastMoveDirection.z * dashSpeed);
        }
        else
        {
            float speed = (IsSprinting() ? sprintSpeed : moveSpeed)
                * MetaProgressSave.GetSpeedMultiplier()
                * RunBuffTracker.SpeedMultiplier
                * externalSpeedMultiplier;
            Vector3 velocity = moveDirection.normalized * speed;
            velocity.y = 0f;
            rb.linearVelocity = velocity;
        }
    }

    private void StartDash()
    {
        isDashing = true;
        dashTimeRemaining = dashDuration;
        dashCooldownRemaining = dashCooldown * MetaProgressSave.GetDashCooldownMultiplier();

        if (animScript != null) animScript.TriggerDash();

    }

    // Stun handling
    public void ApplyStun(float duration)
    {
        if (IsDashing()) return;
        stunTimeRemaining = Mathf.Max(stunTimeRemaining, duration);
        if (!isStunnedLegacy)
            StartCoroutine(StunRoutine(duration));
    }

    public void SetExternalSpeedMultiplier(float mult) => externalSpeedMultiplier = Mathf.Clamp(mult, 0.1f, 2f);
    public void ClearExternalSpeedMultiplier() => externalSpeedMultiplier = 1f;

    public void SetInputLocked(bool locked)
    {
        inputLocked = locked;
        if (locked)
            moveDirection = Vector3.zero;
    }

    public float GetCurrentSpeed()
    {
        if (IsStunned || inputLocked) return 0f;
        return moveDirection.magnitude;
    }

    private IEnumerator StunRoutine(float duration)
    {
        isStunnedLegacy = true;
        isDashing = false;

        if (animScript != null)
        {
            animScript.ResetPoseImmediate();
            animScript.TriggerStun();
        }

        if (stunRenderer != null)
            stunRenderer.material.color = new Color(0.4f, 0.4f, 1f, 1f);

        while (stunTimeRemaining > 0f)
        {
            stunTimeRemaining -= Time.deltaTime;
            yield return null;
        }

        stunTimeRemaining = 0f;
        isStunnedLegacy = false;

        if (stunRenderer != null)
            stunRenderer.material.color = stunOriginalColor;
    }

    public bool IsDashing() => isDashing;
    public Vector3 GetFacingDirection() => aimDirection.sqrMagnitude > 0.01f ? aimDirection : modelTransform.forward;
    public Vector3 GetAimDirection(bool includeVertical = false) => includeVertical ? aimDirection3D : GetFacingDirection();

    private void UpdateAimDirection()
    {
        if (Mouse.current == null || Camera.main == null)
        {
            aimDirection = modelTransform.forward;
            aimDirection3D = modelTransform.forward;
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        Vector3 origin = transform.position + Vector3.up * 0.5f;

        if (Physics.Raycast(ray, out RaycastHit hit, 200f, aimLayers, QueryTriggerInteraction.Ignore))
        {
            aimDirection3D = (hit.point - origin).normalized;
            if (aimDirection3D.sqrMagnitude < 0.01f)
                aimDirection3D = modelTransform.forward;
        }
        else
        {
            Plane groundPlane = new Plane(Vector3.up, origin);
            if (groundPlane.Raycast(ray, out float distance))
            {
                Vector3 hitPoint = ray.GetPoint(distance);
                aimDirection3D = (hitPoint - origin).normalized;
            }
            else
            {
                aimDirection3D = modelTransform.forward;
            }
        }

        Vector3 flatAim = aimDirection3D;
        flatAim.y = 0f;
        aimDirection = flatAim.sqrMagnitude > 0.01f ? flatAim.normalized : modelTransform.forward;
    }
}