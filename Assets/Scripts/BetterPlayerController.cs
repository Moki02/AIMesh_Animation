using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class BetterPlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 4f;
    public float runSpeed = 8f;
    public float rotationSpeed = 10f;
    public bool canSprint = true;

    [Header("Jumping & Gravity")]
    public float jumpHeight = 1.5f;
    public float gravity = -15f;
    public float jumpCutMultiplier = 0.5f;
    
    [Header("Input")]
    public InputActionAsset inputAsset;

    private CharacterController controller;
    private Animator animator;
    private Vector3 velocity;
    private bool isGrounded;
    
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction sprintAction;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        if (inputAsset != null)
        {
            var playerMap = inputAsset.FindActionMap("Player");
            moveAction = playerMap.FindAction("Move");
            jumpAction = playerMap.FindAction("Jump");
            sprintAction = playerMap.FindAction("Sprint");
        }
    }

    void OnEnable() { if (inputAsset != null) inputAsset.Enable(); }
    void OnDisable() { if (inputAsset != null) inputAsset.Disable(); }

    void Update()
    {
        HandleGroundCheck();
        HandleMovement();
        HandleJump();
        UpdateAnimator();
    }

    void HandleGroundCheck()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
    }

    void HandleMovement()
    {
        if (moveAction == null) return;

        Vector2 input = moveAction.ReadValue<Vector2>();
        
        Transform cameraTransform = Camera.main != null ? Camera.main.transform : null;

        Vector3 direction = Vector3.zero;

        if (cameraTransform != null)
        {
            Vector3 cameraForward = cameraTransform.forward;
            Vector3 cameraRight = cameraTransform.right;

            cameraForward.y = 0f;
            cameraRight.y = 0f;

            cameraForward.Normalize();
            cameraRight.Normalize();

            direction = (cameraForward * input.y + cameraRight * input.x).normalized;
        }
        else
        {
            direction = new Vector3(input.x, 0, input.y).normalized;
        }

        float targetSpeed = walkSpeed;
        if (canSprint && sprintAction != null && sprintAction.IsPressed())
        {
            targetSpeed = runSpeed;
        }

        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            
            Quaternion rotation = Quaternion.Euler(0f, targetAngle, 0f);
            transform.rotation = Quaternion.Lerp(transform.rotation, rotation, Time.deltaTime * rotationSpeed);

            controller.Move(direction * targetSpeed * Time.deltaTime);
        }
    }

    void HandleJump()
    {
        if (jumpAction == null) return;

        if (jumpAction.triggered && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            
            if (animator != null) animator.SetTrigger("Jump");
        }

        if (jumpAction.WasReleasedThisFrame() && velocity.y > 0)
        {
            velocity.y *= jumpCutMultiplier;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void UpdateAnimator()
    {
        if (animator == null) return;

        float animSpeed = 0f;
        
        if (moveAction != null)
        {
            Vector2 input = moveAction.ReadValue<Vector2>();
            bool isSprinting = sprintAction != null && sprintAction.IsPressed();
            animSpeed = input.magnitude > 0.1f ? (isSprinting ? 1f : 0.5f) : 0f;
        }
        
        animator.SetFloat("Speed", Mathf.Lerp(animator.GetFloat("Speed"), animSpeed, Time.deltaTime * 5f));
        
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetFloat("VerticalVelocity", velocity.y);
    }
}
