using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public CharacterController controller;
    public float speed = 12f;
    public float gravity = -9.81f * 2;
    public float jumpHeight = 3f;
 
    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    [Header("Input Actions")]
    public InputActionReference moveAction;
    public InputActionReference jumpAction;
 
    private Vector3 velocity;
    private bool isGrounded;
    private Vector2 moveInput;

    void OnEnable()
    {
        if (moveAction != null)
        {
            moveAction.action.Enable();
        }
        if (jumpAction != null)
        {
            jumpAction.action.Enable();
        }
    }

    void OnDisable()
    {
        if (moveAction != null)
        {
            moveAction.action.Disable();
        }
        if (jumpAction != null)
        {
            jumpAction.action.Disable();
        }
    }
 
    // Update is called once per frame
    void Update()
    {
        //checking if we hit the ground to reset our falling velocity, otherwise we will fall faster the next time
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
       // Debug.Log("Is Grounded: " + isGrounded);
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Read movement input from the new Input System
        if (moveAction != null)
        {
            moveInput = moveAction.action.ReadValue<Vector2>();
        }

        float x = moveInput.x;
        float z = moveInput.y;

        // Get camera's forward and right vectors, ignoring y for horizontal movement
        Transform cam = Camera.main.transform;
        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 move = camRight * x + camForward * z;

        controller.Move(move * speed * Time.deltaTime);
 
        //check if the player is on the ground so he can jump
        if (jumpAction != null && jumpAction.action.WasPressedThisFrame() && isGrounded)
        {
            //the equation for jumping
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
 
        velocity.y += gravity * Time.deltaTime;
 
        controller.Move(velocity * Time.deltaTime);
    }
}