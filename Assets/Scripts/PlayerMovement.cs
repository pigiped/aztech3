using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class PlayerMovement : MonoBehaviour
{

    public CharacterController controller;

    public float speed = 12f;
    public float runModifier = 2f;
    public float gravity = -9.81f;
    public float jumpHeight = 3f;

    public Transform groundCheck;
    public float movementGroundDistance;
    public float soundGroundDistance;
    public LayerMask groundMask;
    public AudioSource audioSource;

    Vector3 velocity;
    [SerializeField] bool isGrounded;
    bool isMoving;
    bool isRunning;
    string groundTag;
    float footstepDelay = 1f;
    float walkingDelay = .8f;
    float runningDelay = 0.3f;
    int maxJumpCount = 2;
    [SerializeField] int jumpCount;

    public bool GetIsMoving()
    {
        return isMoving;
    }

    public bool GetIsRunning()
    {
        return isRunning;
    }

    private void FootStepRoutine()
    {
        CheckGroundTag();
        AudioManager.instance.PlayPlayerFootstep(groundTag);
    }
    private void CheckGroundTag()
    {
        if (isGrounded && Physics.OverlapSphere(groundCheck.position, soundGroundDistance, groundMask) != null)
        {
            groundTag = Physics.OverlapSphere(groundCheck.position, soundGroundDistance, groundMask)[0].tag;
        }
    }
    
    private void FootstepTimer()
    {
        footstepDelay -= Time.deltaTime;
        if (footstepDelay <= 0)
        {
            FootStepRoutine();
            if (isRunning)
            {
                footstepDelay = runningDelay;
            }
            else
            {
                footstepDelay = walkingDelay;
            }
        }
    }

    private void Start()
    {
        jumpCount = maxJumpCount;
    }

    void Update()
    {
        Debug.DrawRay(groundCheck.position, groundCheck.position + Vector3.up);
        Debug.DrawRay(groundCheck.position, groundCheck.position + Vector3.left);
        Debug.DrawRay(groundCheck.position, groundCheck.position + Vector3.right);
        Debug.DrawRay(groundCheck.position, groundCheck.position + Vector3.down);
        Debug.DrawRay(groundCheck.position, groundCheck.position + Vector3.forward);
        Debug.DrawRay(groundCheck.position, groundCheck.position + Vector3.back);
        isGrounded = Physics.CheckSphere(groundCheck.position, movementGroundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;

            if(jumpCount < maxJumpCount)
            {
                jumpCount = maxJumpCount;
            }
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        if(x != 0 || z != 0)
        {
            isMoving = true;
        }
        else
        {
            isMoving = false;
        }

        Vector3 move = transform.right * x + transform.forward * z;

        if(Input.GetKey(KeyCode.LeftShift))
        {
            move *= runModifier;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            isRunning = true;
        }
        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            isRunning = false;
        }

        controller.Move(move * speed * Time.deltaTime);
        
        if(isGrounded && (x != 0 || z != 0))
        {
            audioSource.enabled = true;
        }
        else
        {
            audioSource.enabled = false;
        }

        if (Input.GetButtonDown("Jump") && (isGrounded || jumpCount > 0))
        {
            jumpCount--;
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);

        FootstepTimer();
    }
}
