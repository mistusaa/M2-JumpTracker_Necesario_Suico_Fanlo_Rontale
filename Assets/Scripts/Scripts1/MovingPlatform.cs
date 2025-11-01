using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Vector3 endOffset = new Vector3(0, 0, 2f);
    public float speed = 2f;
    private Vector3 startPoint;
    private Vector3 endPoint;
    private bool movingForward = true;
    private float t = 0f;
    public Vector3 DeltaThisFrame { get; private set; }

    private Vector3 lastPosition;

    void Start()
    {
        startPoint = transform.position;
        endPoint = startPoint + endOffset;
        lastPosition = transform.position;
    }

    void Update()
    {
        // Move platform back and forth using matrices
        t += (movingForward ? 1 : -1) * Time.deltaTime * speed * 0.2f;

        if (t >= 1f)
        {
            t = 1f;
            movingForward = false;
        }
        else if (t <= 0f)
        {
            t = 0f;
            movingForward = true;
        }

        Vector3 newPosition = Vector3.Lerp(startPoint, endPoint, t);
        DeltaThisFrame = newPosition - transform.position; // movement since last frame

        Matrix4x4 moveMatrix = Matrix4x4.Translate(DeltaThisFrame);
        transform.position = moveMatrix.MultiplyPoint3x4(transform.position);

        lastPosition = transform.position;
    }
}
