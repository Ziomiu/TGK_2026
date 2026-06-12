using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 6f;
    public float jumpForce = 5f;
    public float gravity = -9.81f;

    [Header("Footsteps")]
    public AudioSource audioSource;
    public AudioClip footstepSound;

    private CharacterController controller;
    private Vector3 velocity;

    private PlayerControls controls;
    private Vector2 moveInput;
    private Animator animator;

    void Awake()
    {
        controls = new PlayerControls();

        controls.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Player.Move.canceled += ctx => moveInput = Vector2.zero;

        controls.Player.Jump.performed += ctx => Jump();
    }

    void OnEnable()
    {
        controls.Enable();
    }

    void OnDisable()
    {
        controls.Disable();
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        // Configure the AudioSource
        if (audioSource != null && footstepSound != null)
        {
            audioSource.clip = footstepSound;
            audioSource.loop = true;
            audioSource.playOnAwake = false;
        }
    }

    void Update()
    {
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;

        controller.Move(move * speed * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        float currentSpeed = move.magnitude;
        animator.SetFloat("Speed", currentSpeed);

        HandleFootsteps(currentSpeed);
    }

    void Jump()
    {
        if (controller.isGrounded)
        {
            velocity.y = jumpForce;
        }
    }

    void HandleFootsteps(float currentSpeed)
    {
        if (audioSource == null || footstepSound == null)
            return;

        bool isMoving = currentSpeed > 0.1f && controller.isGrounded;

        if (isMoving)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
        else
        {
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }
    }
}