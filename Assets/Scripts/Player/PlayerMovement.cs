using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float rotationSpeed = 720f;
    
    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 25f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;
    
    [Header("References")]
    [SerializeField] private Transform modelTransform; 
    // CHANGE 1: Swapped Animator for our new script
    [SerializeField] private PlayerProceduralAnim animScript; 
    
    private Rigidbody rb;
    private Vector3 moveDirection;
    private Vector3 lastMoveDirection = Vector3.forward;
    
    private bool isDashing = false;
    private float dashTimeRemaining;
    private float dashCooldownRemaining;

    private PlayerInputActions inputActions;
    private InputAction moveAction;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        inputActions = new PlayerInputActions();
        moveAction = inputActions.Player.Move;
        
        if (modelTransform == null) modelTransform = transform;
        // Auto-find the new animation script
        if (animScript == null) animScript = GetComponent<PlayerProceduralAnim>();
    }

    private void OnEnable()
    {
        inputActions.Player.Dash.performed += OnDashPerformed;
        inputActions.Player.Move.Enable();
        inputActions.Player.Dash.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Dash.performed -= OnDashPerformed;
        inputActions.Player.Move.Disable();
        inputActions.Player.Dash.Disable();
    }

    private void OnDashPerformed(InputAction.CallbackContext context)
    {
        if (!isDashing && dashCooldownRemaining <= 0)
        {
            StartDash();
        }
    }

    void Update()
    {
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
        
        if (dashCooldownRemaining > 0) dashCooldownRemaining -= Time.deltaTime;
        
        if (isDashing)
        {
            dashTimeRemaining -= Time.deltaTime;
            if (dashTimeRemaining <= 0) isDashing = false;
        }
        
        if (moveDirection.magnitude > 0.1f && !isDashing)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            modelTransform.rotation = Quaternion.RotateTowards(
                modelTransform.rotation, 
                targetRotation, 
                rotationSpeed * Time.deltaTime
            );
            lastMoveDirection = moveDirection;
        }

        // CHANGE 2: Call the code animation
        if (animScript != null)
        {
            bool isMoving = moveDirection.magnitude > 0.1f;
            animScript.HandleRunAnimation(isMoving, rb.linearVelocity);
        }
    }

    void FixedUpdate()
    {
        if (isDashing)
        {
            rb.linearVelocity = new Vector3(lastMoveDirection.x * dashSpeed, rb.linearVelocity.y, lastMoveDirection.z * dashSpeed);
        }
        else
        {
            Vector3 velocity = moveDirection.normalized * moveSpeed;
            velocity.y = rb.linearVelocity.y;
            rb.linearVelocity = velocity;
        }
    }

    private void StartDash()
    {
        isDashing = true;
        dashTimeRemaining = dashDuration;
        dashCooldownRemaining = dashCooldown;

        // CHANGE 3: Trigger the squash/stretch dash
        if (animScript != null) animScript.TriggerDash();

        Debug.Log("Dash!");
    }

    public bool IsDashing() => isDashing;
    public Vector3 GetFacingDirection() => modelTransform.forward;
}