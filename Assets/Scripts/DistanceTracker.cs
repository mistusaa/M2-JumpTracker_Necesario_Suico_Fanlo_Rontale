using UnityEngine;
using TMPro; // We need this line to use TextMeshPro UI elements

public class DistanceTracker : MonoBehaviour
{
    [Header("UI Reference")]
    // Drag your UI Text element here in the Inspector
    public TextMeshProUGUI jumpDistanceText;

    [Header("Player Components")]
    // This script needs a reference to your CharacterController
    // to know when you are grounded.
    private CharacterController controller;

    // State tracking variables
    private bool wasGrounded;        // Was the player on the ground last frame?
    private Vector3 jumpStartPosition; // Where did the player take off from?

    void Start()
    {
        // Get the CharacterController attached to this same GameObject
        controller = GetComponent<CharacterController>();

        if (controller == null)
        {
            Debug.LogError("DistanceTracker requires a CharacterController component on the player.");
        }

        // Assume the player starts on the ground
        wasGrounded = controller.isGrounded; // Use the controller's state at start
        
        if (jumpDistanceText != null)
        {
            jumpDistanceText.text = "Last Jump: 0.00m";
        }
    }

    void Update()
    {
        if (controller == null) return; // Stop if we don't have a controller

        // Check the player's current grounded status
        bool isGrounded = controller.isGrounded;

        // --- 1. DETECT JUMP (Takeoff) ---
        // We just left the ground (wasGrounded was true, but isGrounded is now false)
        if (!isGrounded && wasGrounded)
        {
            // This is the moment of takeoff! Record our position.
            jumpStartPosition = transform.position;
            // Optional: Update UI to show we are in the air
            if (jumpDistanceText != null)
            {
                jumpDistanceText.text = "Jumping...";
            }
        }

        // --- 2. DETECT LANDING ---
        // We just landed (wasGrounded was false, but isGrounded is now true)
        if (isGrounded && !wasGrounded)
        {
            // This is the moment of landing! Record our end position.
            Vector3 jumpEndPosition = transform.position;

            // --- Calculation Added Here ---

            // Calculate horizontal-only distance
            // We create new vectors with y=0 to ignore vertical change
            Vector3 startPosHorizontal = new Vector3(jumpStartPosition.x, 0, jumpStartPosition.z);
            Vector3 endPosHorizontal = new Vector3(jumpEndPosition.x, 0, jumpEndPosition.z);

            // Use Vector3.Distance on the horizontal-only vectors
            float distance = Vector3.Distance(startPosHorizontal, endPosHorizontal);

            // Update the UI Text
            if (jumpDistanceText != null)
            {
                // Format the distance to 2 decimal places (e.g., "3.45m")
                jumpDistanceText.text = "Last Jump: " + distance.ToString("F2") + "m";
            }
        }

        // --- 3. UPDATE STATE ---
        // Store the current grounded state for the next frame's comparison
        wasGrounded = isGrounded;
    }
}