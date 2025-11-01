using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseMovement : MonoBehaviour
{
    [Header("Camera Settings")]
    public float mouseSensitivity = 100f;
    public Camera playerCamera;
 
    [Header("Input")]
    public InputActionReference lookAction;
 
    private float xRotation = 0f;
    private float YRotation = 0f;
    private Vector2 lookInput;
 
    void Start()
    {
        //Locking the cursor to the middle of the screen and making it invisible
        Cursor.lockState = CursorLockMode.Locked;
        
        // Enable the look action
        if (lookAction != null)
        {
            lookAction.action.Enable();
        }
        //Debug.Log("Mouse locked");
    }

    void OnEnable()
    {
        if (lookAction != null)
        {
            lookAction.action.Enable();
        }
    }

    void OnDisable()
    {
        if (lookAction != null)
        {
            lookAction.action.Disable();
        }
    }
 
    void Update()
    {
        // Read input from the new Input System
        if (lookAction != null)
        {
            lookInput = lookAction.action.ReadValue<Vector2>();
        }

        float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;
        float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;
 
        //control rotation around x axis (Look up and down)
        xRotation -= mouseY;
 
        //we clamp the rotation so we cant Over-rotate (like in real life)
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
 
        //control rotation around y axis (Look left and right)
        YRotation += mouseX;
 
        //applying rotations - camera only rotates up/down, player body rotates left/right
        playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.localRotation = Quaternion.Euler(0f, YRotation, 0f);
    }
}