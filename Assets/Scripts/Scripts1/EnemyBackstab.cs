using UnityEngine;
using TMPro;

public class EnemyBackstab : MonoBehaviour
{
    public Transform player;
    public float backstabDistance = 2f;
    public float dotThreshold = -0.5f;
    public TextMeshProUGUI feedbackText;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryBackstab();
        }
    }

    void TryBackstab()
    {
        Vector3 toPlayer = (player.position - transform.position);
        float dist = toPlayer.magnitude;
        if (dist > backstabDistance)
        {
            feedbackText.text = "Too far!";
            return;
        }

        Vector3 dirToPlayer = toPlayer.normalized;
        float dot = Vector3.Dot(transform.forward, dirToPlayer);

        if (dot <= dotThreshold)
        {
            feedbackText.text = "Backstab Successful!";
            feedbackText.color = Color.green;
            Destroy(gameObject); // Enemy disappears
        }
        else
        {
            feedbackText.text = "Attack Failed!";
        }
    }
}
