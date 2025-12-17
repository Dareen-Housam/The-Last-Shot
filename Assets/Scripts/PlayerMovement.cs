using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public Animator anim;

    [Header("Movement")]
    public float walkSpeed = 2.0f;
    public float runSpeed = 5.5f;
    public float jumpHeight = 1.2f;
    public float gravity = -15.0f;

    [Header("Smoothing")]
    public float speedSmoothTime = 0.1f;
    public float turnSmoothTime = 0.1f;

    // --- 1. NEW AUDIO SECTION ---
    [Header("Audio")]
    public AudioSource playerAudioSource; // Drag AudioSource here
    public AudioClip jumpSound;           // Drag Jump Sound here
    // ----------------------------

    // Private variables
    private float animationBlend;
    private float speedVelocity;
    private float verticalVelocity;
    private float terminalVelocity = 53.0f;

    // Animator IDs 
    private int _animIDSpeed;
    private int _animIDGrounded;
    private int _animIDJump;
    private int _animIDFreeFall;
    private int _animIDMotionSpeed;

    void Start()
    {
        if (controller == null) controller = GetComponent<CharacterController>();
        if (anim == null) anim = GetComponentInChildren<Animator>();

        AssignAnimationIDs();
    }

    void Update()
    {
        bool isGrounded = CheckGrounded();
        Move(isGrounded);
        JumpAndGravity(isGrounded);
        UpdateAnimator(isGrounded);
    }

    private void AssignAnimationIDs()
    {
        _animIDSpeed = Animator.StringToHash("Speed");
        _animIDGrounded = Animator.StringToHash("Grounded");
        _animIDJump = Animator.StringToHash("Jump");
        _animIDFreeFall = Animator.StringToHash("FreeFall");
        _animIDMotionSpeed = Animator.StringToHash("MotionSpeed");
    }

    private bool CheckGrounded()
    {
        if (controller.isGrounded) return true;
        return Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, 0.2f);
    }

    private void Move(bool isGrounded)
    {
        float x = 0; float z = 0;
        bool sprint = false;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed) x = -1;
            if (Keyboard.current.dKey.isPressed) x = 1;
            if (Keyboard.current.wKey.isPressed) z = 1;
            if (Keyboard.current.sKey.isPressed) z = -1;
            if (Keyboard.current.leftShiftKey.isPressed) sprint = true;
        }

        Vector3 inputDir = new Vector3(x, 0, z).normalized;
        float targetSpeed = sprint ? runSpeed : walkSpeed;

        if (inputDir == Vector3.zero) targetSpeed = 0.0f;

        animationBlend = Mathf.SmoothDamp(animationBlend, targetSpeed, ref speedVelocity, speedSmoothTime);
        if (animationBlend < 0.01f) animationBlend = 0f;

        Vector3 move = (transform.right * inputDir.x + transform.forward * inputDir.z) * animationBlend;
        move.y = verticalVelocity;

        controller.Move(move * Time.deltaTime);
    }

    private void JumpAndGravity(bool isGrounded)
    {
        if (isGrounded)
        {
            if (verticalVelocity < 0.0f) verticalVelocity = -2f;

            // Jump
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                // --- 2. PLAY JUMP SOUND HERE ---
                if (playerAudioSource != null && jumpSound != null)
                {
                    playerAudioSource.PlayOneShot(jumpSound);
                }
                // -------------------------------

                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                if (anim) anim.SetBool(_animIDJump, true);
            }
        }

        if (verticalVelocity < terminalVelocity)
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
    }

    private void UpdateAnimator(bool isGrounded)
    {
        if (anim == null) return;

        anim.SetFloat(_animIDMotionSpeed, 1.0f);
        anim.SetBool(_animIDGrounded, isGrounded);
        anim.SetBool(_animIDFreeFall, !isGrounded && verticalVelocity < 0);
        anim.SetFloat(_animIDSpeed, animationBlend);

        if (verticalVelocity < 0) anim.SetBool(_animIDJump, false);
    }
}