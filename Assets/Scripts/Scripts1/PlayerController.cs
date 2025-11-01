using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpHeight = 2f;
    public float gravity = -20f;
    public float mouseSensitivity = 2f;

    [Header("References")]
    public Transform playerCamera;
    public Transform enemy; // assign your enemy here
    public TextMeshProUGUI positionText;
    public TextMeshProUGUI feedbackText;
    public TextMeshProUGUI jumpDistanceText;

    [Header("Respawn Settings")]
    public Vector3 respawnPoint = new Vector3(0, 50, 0);
    public float fallThreshold = -45f;

    private CharacterController controller;
    private float verticalRotation = 0f;
    private Vector3 velocity;
    private bool isGrounded;
    private bool canJump = true;

    // --- Jump distance tracking ---
    private bool wasGrounded;
    private Vector3 jumpStartPosition;

    // --- Moving platform tracking ---
    private Transform currentPlatform = null;
    private Vector3 lastPlatformPosition;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        respawnPoint = transform.position;

        wasGrounded = controller.isGrounded;

        if (feedbackText) feedbackText.text = "";
        if (jumpDistanceText) jumpDistanceText.text = "Last Jump: 0.00m";
    }

    void Update()
    {
        // --- Ground check ---
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
            canJump = true;
        }

        // --- Mouse Look ---
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        transform.Rotate(Vector3.up * mouseX);
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -90f, 90f);
        playerCamera.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);

        // --- Movement ---
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        controller.Move(move * moveSpeed * Time.deltaTime);

        // --- Jump ---
        if (Input.GetButtonDown("Jump") && isGrounded && canJump)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            canJump = false;
        }

        // --- Gravity ---
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // --- Sticky Platform Sync ---
        if (currentPlatform != null)
        {
            Vector3 platformMovement = currentPlatform.position - lastPlatformPosition;
            if (platformMovement.magnitude > 0.0001f && isGrounded)
            {
                controller.Move(platformMovement);
            }
            lastPlatformPosition = currentPlatform.position;
        }

        // --- Position Display ---
        if (positionText)
        {
            Vector3 pos = transform.position;
            positionText.text = $"Position: X={pos.x:F1} Y={pos.y:F1} Z={pos.z:F1}";
        }

        // --- Backstab ---
        if (Input.GetMouseButtonDown(0))
        {
            TryBackstab();
        }

        // --- Jump Distance ---
        HandleJumpDistance();

        // --- Respawn ---
        if (transform.position.y < fallThreshold)
        {
            Respawn();
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider.CompareTag("MovingPlatform"))
        {
            if (currentPlatform != hit.collider.transform)
            {
                currentPlatform = hit.collider.transform;
                lastPlatformPosition = currentPlatform.position;
            }
        }
        else
        {
            currentPlatform = null;
        }
    }

    void HandleJumpDistance()
    {
        bool currentlyGrounded = controller.isGrounded;

        // Takeoff
        if (!currentlyGrounded && wasGrounded)
        {
            jumpStartPosition = transform.position;
            if (jumpDistanceText)
                jumpDistanceText.text = "Jumping...";
        }

        // Landing
        if (currentlyGrounded && !wasGrounded)
        {
            Vector3 jumpEndPosition = transform.position;

            Vector3 startFlat = new Vector3(jumpStartPosition.x, 0, jumpStartPosition.z);
            Vector3 endFlat = new Vector3(jumpEndPosition.x, 0, jumpEndPosition.z);
            float distance = Vector3.Distance(startFlat, endFlat);

            if (jumpDistanceText)
                jumpDistanceText.text = "Last Jump: " + distance.ToString("F2") + "m";
        }

        wasGrounded = currentlyGrounded;
    }

    void TryBackstab()
    {
        if (enemy == null || feedbackText == null) return;

        Vector3 directionToPlayer = (transform.position - enemy.position).normalized;
        Vector3 enemyForward = enemy.forward;
        float dot = Vector3.Dot(enemyForward, directionToPlayer);

        if (dot > 0.7f)
        {
            feedbackText.text = "Backstab Successful";
            feedbackText.color = Color.green;
        }
        else
        {
            feedbackText.text = "Attack Failed";
            feedbackText.color = Color.red;
        }
    }

    void Respawn()
    {
        controller.enabled = false;
        transform.position = respawnPoint;
        velocity = Vector3.zero;
        controller.enabled = true;
    }
}
