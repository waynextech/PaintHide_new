using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float rotationSpeed = 12f;

    [Header("Jump")]
    public float gravity = -20f;
    public float jumpHeight = 2f;

    private CharacterController controller;
    private Animator animator;
    private Joystick joystick;
    private Transform cameraTransform;

    private Vector3 velocity;
    private Vector2 moveInput;
    private bool runPressed;
    private bool jumpPressed;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        joystick = FindAnyObjectByType<Joystick>();

        Camera cam = GetComponentInChildren<Camera>(true);

        if (cam != null)
            cameraTransform = cam.transform;

        Debug.Log("Player Initialized");
    }
    void Update()
    {
        if (controller == null)
            return;

        if (cameraTransform == null)
            return;

        GroundCheck();
        Move();
        Jump();
        ApplyGravity();
        UpdateAnimator();
    }


    void GroundCheck()
    {
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;
    }

    void Move()
    {
        float horizontal = moveInput.x;
        float vertical = moveInput.y;


        if (joystick != null)
        {
            Vector2 joy = joystick.InputDirection;

            if (joy.sqrMagnitude > 0.001f)
            {
                horizontal = joy.x;
                vertical = joy.y;
            }
        }

        Vector3 input = new Vector3(horizontal, 0, vertical);

        if (input.sqrMagnitude < 0.01f)
            return;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = forward * vertical + right * horizontal;


        bool hasKeyboardInput = moveInput.sqrMagnitude > 0.01f;

        bool running = hasKeyboardInput && runPressed;

        if (joystick != null && joystick.Magnitude >= 0.9f)
            running = true;

        float speed = running ? runSpeed : walkSpeed;

        // DEBUG


        controller.Move(moveDirection.normalized * speed * Time.deltaTime);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.LookRotation(moveDirection),
            rotationSpeed * Time.deltaTime
        );
    }
    void Jump()
    {
        // Check mobile jump first
        if (MobileInput.Instance != null &&
            MobileInput.Instance.JumpPressed)
        {
            jumpPressed = true;
            MobileInput.Instance.ConsumeJump();
        }

        bool jump = jumpPressed;
        jumpPressed = false;

        if (jump && controller.isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            if (animator != null)
                animator.SetTrigger("Jump");
        }
    }

    void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }

    void UpdateAnimator()
    {
        if (animator == null)
            return;

        float moveSpeed = 0;

        float horizontal = moveInput.x;
        float vertical = moveInput.y;

        if (joystick != null && joystick.Magnitude > 0.01f)
        {
            horizontal = joystick.InputDirection.x;
            vertical = joystick.InputDirection.y;
        }

        if (Mathf.Abs(horizontal) > 0.05f ||
            Mathf.Abs(vertical) > 0.05f)
        {
            bool hasKeyboardInput = moveInput.sqrMagnitude > 0.01f;

            bool running = hasKeyboardInput && runPressed;

            if (joystick != null && joystick.Magnitude >= 0.9f)
                running = true;

            moveSpeed = running ? 4f : 2f;
        }

        animator.SetFloat("Speed", moveSpeed);
        Debug.Log("Animator Speed = " + moveSpeed);
        animator.SetBool("IsGrounded", controller.isGrounded);
    }
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnRun(InputValue value)
    {
        runPressed = value.isPressed;

        Debug.Log("Run Pressed = " + runPressed);
    }
    public void OnJump(InputValue value)
    {
        if (value.isPressed)
            jumpPressed = true;
    }
}