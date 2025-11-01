using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PressurePlate : MonoBehaviour
{
    [Header("UI Feedback")]
    public TextMeshProUGUI messageText;   // Assign a TMP text in Canvas
    public string nextSceneName = "NextLevel"; // The name of your next scene
    public float delayBeforeLoad = 3f;    // 3-second delay

    private bool activated = false;       // Prevent multiple triggers

    private void OnTriggerEnter(Collider other)
    {
        // Check if the player stepped on it
        if (other.CompareTag("Player") && !activated)
        {
            activated = true;  // Prevent re-trigger
            StartCoroutine(LevelComplete());
        }
    }

    private System.Collections.IEnumerator LevelComplete()
    {
        // Display the message
        if (messageText != null)
        {
            messageText.text = "LEVEL COMPLETE!";
        }

        // Wait 3 seconds
        yield return new WaitForSeconds(delayBeforeLoad);

        // Load the next scene
        SceneManager.LoadScene("nextlevel");
    }
}
