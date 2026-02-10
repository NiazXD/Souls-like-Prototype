using UnityEngine;
using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;

public class Player_Movement : MonoBehaviour
{
    public Transform cameraTransform;
    public PlayerStaminiaManager staminiaManager;

    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 10f;
    public float gravity = -9.81f;
    public float rotationSpeed = 10f;
    public bool canMove = true;

    float yVelocity;

    CharacterController controller;
    Animator animator;

    bool isSprinting;
    float inputCalc;


    float shiftHoldTimer;
    bool shiftHeld;

    [Header("Lock On")]
    public bool isLockedOn;
    public Transform lockTarget;

    public float rollSpeed = 8f;
    public float rollDuration = 0.6f;
    public float rollStaminaCost = 20f;

    public bool isRolling;
    float rollTimer;
    Vector3 rollDirection;


    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        staminiaManager=GetComponent<PlayerStaminiaManager>();
    }

    void Update()
    {
        if (!canMove)
            return;

        HandleShiftInput();

        if (!isRolling)
            Move();

        HandleRoll();
        HandleSprintStaminiaCost();
        HandleAnimation();
    }

    void HandleRoll()
    {
        if (!isRolling)
            return;

        rollTimer += Time.deltaTime;

        controller.Move(rollDirection * rollSpeed * Time.deltaTime);

        if (rollTimer >= rollDuration)
        {
            isRolling = false;
            rollTimer = 0f;
        }
    }

    void Move()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 input = new Vector3(h, 0f, v).normalized;
        inputCalc = input.magnitude;

        float currentSpeed = isSprinting ? sprintSpeed : walkSpeed;

        if (input.magnitude > 0.1f)
        {
            Vector3 camForward = cameraTransform.forward;
            Vector3 camRight = cameraTransform.right;

            camForward.y = 0;
            camRight.y = 0;

            camForward.Normalize();
            camRight.Normalize();

            Vector3 moveDir;

            if (isLockedOn)
            {
                moveDir = cameraTransform.right * input.x +
                          cameraTransform.forward * input.z;
            }
            else
            {
                moveDir = cameraTransform.forward * input.z +
                          cameraTransform.right * input.x;
            }

            moveDir.y = 0;
            moveDir.Normalize();

            if (isLockedOn && lockTarget != null && !isSprinting)
            {
                Vector3 lookDir = lockTarget.position - transform.position;
                lookDir.y = 0f;

                Quaternion lockRot = Quaternion.LookRotation(lookDir);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    lockRot,
                    rotationSpeed * Time.deltaTime
                );
            }
            else if (moveDir.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDir);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );
            }

            controller.Move(moveDir * currentSpeed * Time.deltaTime);
        }
    }

    void HandleAnimation()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        animator.SetBool("Walking Forward", false);
        animator.SetBool("Walking Backward", false);
        animator.SetBool("Running Forward", false);
        animator.SetBool("Strafing Left", false);
        animator.SetBool("Strafing Right", false);

        animator.SetBool("IsLockedOn", isLockedOn);
        
        
        if (isLockedOn && !isSprinting)
        {
            animator.SetBool("Walking Forward", v > 0.1f);
            animator.SetBool("Walking Backward", v < -0.1f);
            animator.SetBool("Strafing Left", h < -0.1f);
            animator.SetBool("Strafing Right", h > 0.1f);
            return;
        }

        
        if (inputCalc > 0.1f)
        {
            if (isSprinting)
                animator.SetBool("Running Forward", true);
            else
                animator.SetBool("Walking Forward", true);
        }
    }


    void HandleShiftInput()
    {
        if (staminiaManager.currentStaminia <= 2f || isRolling)
            return;

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            shiftHeld = true;
            shiftHoldTimer = 0f;
            isSprinting = false;
        }

        if (shiftHeld)
        {
            shiftHoldTimer += Time.deltaTime;

            if (shiftHoldTimer >= 0.2f && !isRolling)
            {
                isSprinting = true;
            }
        }

        if (Input.GetKeyUp(KeyCode.LeftShift))
        {

            if (shiftHoldTimer < 0.2f && !isRolling)
            {
                TryRoll();
            }

            shiftHeld = false;
            isSprinting = false;
        }

        if (isRolling)
        {
            animator.SetBool("Running Forward", false);
            animator.SetBool("Walking Forward", false);
            return;
        }
    }

    void TryRoll()
    {
        if (isRolling || staminiaManager.currentStaminia < rollStaminaCost)
            return;

        staminiaManager.StaminaiaCost(rollStaminaCost, 1.5f);

        isRolling = true;
        rollTimer = 0f;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 inputDir = new Vector3(h, 0f, v);

        if (inputDir.magnitude < 0.1f)
            inputDir = transform.forward;

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0;
        camRight.y = 0;

        rollDirection = (camForward * inputDir.z + camRight * inputDir.x).normalized;

        transform.rotation = Quaternion.LookRotation(rollDirection);

        animator.SetTrigger("Roll");
    }

    void HandleSprintStaminiaCost()
    {
        if (isSprinting)
        {
            staminiaManager.StaminaiaCost(30 * Time.deltaTime, 1.5f);
        }

        if(isSprinting && staminiaManager.currentStaminia <= 0)
        {
            isSprinting = false;
            shiftHeld = false;
        }
    }
}
