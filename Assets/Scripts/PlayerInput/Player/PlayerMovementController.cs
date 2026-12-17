using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(PlayerInputHandler))]
public class PlayerMovementController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float sprintMultiplier = 2f;

    [Header("Jump & Gravity")]
    [SerializeField] private float jumpHeight = 5f;
    [SerializeField] private float gravity = -100f;

    [Header("Ground Check Settings")]
    [Tooltip("A Transform positioned at the base of the player, used as the origin for the ground check sphere.")]
    [SerializeField] private Transform groundCheckPoint;
    [Tooltip("Radius of the sphere used to check for ground.")]
    [SerializeField] private float groundCheckRadius = 0.3f;

    private CharacterController controller;
    private PlayerInputHandler inputHandler;
    private PlayerSound playerSound;
    private Vector3 velocity;
    private bool isGrounded;
    private bool wasGrounded = true;
    private bool jumpRequestedThisFrame = false;

    private const int GROUND_LAYER_INDEX = 3;
    private int groundLayerMask_Internal;

    public bool IsGroundedRaw => isGrounded;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        inputHandler = GetComponent<PlayerInputHandler>();
        playerSound = GetComponent<PlayerSound>();
        if (playerSound == null)
        {
            Debug.LogError("PlayerSound component not found on PlayerMovementController's GameObject!", this);
        }

        if (inputHandler != null)
        {
            inputHandler.JumpActionPerformed += OnJumpInput;
        }
        groundLayerMask_Internal = (1 << GROUND_LAYER_INDEX);

        if (groundCheckPoint != null)
        {
            wasGrounded = Physics.CheckSphere(
               groundCheckPoint.position,
               groundCheckRadius,
               groundLayerMask_Internal,
               QueryTriggerInteraction.Ignore
           );
        }
        else
        {
            wasGrounded = controller.isGrounded;
        }
    }

    private void OnDestroy()
    {
        if (inputHandler != null)
        {
            inputHandler.JumpActionPerformed -= OnJumpInput;
        }
    }

    private void OnJumpInput()
    {
        jumpRequestedThisFrame = true;
    }

    private void Update()
    {
        HandleGround();
        HandleMove();
        HandleGravity();

        jumpRequestedThisFrame = false;
        wasGrounded = isGrounded;
    }

    private void HandleGround()
    {

        if (groundCheckPoint != null)
        {
            isGrounded = Physics.CheckSphere(
                groundCheckPoint.position,
                groundCheckRadius,
                groundLayerMask_Internal,
                QueryTriggerInteraction.Ignore
            );
        }
        else
        {
            isGrounded = controller.isGrounded;
        }

        if (isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }
    }

    private void HandleMove()
    {
        Vector3 dir = transform.right * inputHandler.MoveInput.x + transform.forward * inputHandler.MoveInput.y;
        float currentSpeed = inputHandler.SprintActive ? speed * sprintMultiplier : speed;
        controller.Move(dir.normalized * currentSpeed * Time.deltaTime);

        if (jumpRequestedThisFrame && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    private void HandleGravity()
    {
        if (!isGrounded)
        {
            velocity.y += gravity * Time.deltaTime;
        }
        controller.Move(velocity * Time.deltaTime);
    }
}