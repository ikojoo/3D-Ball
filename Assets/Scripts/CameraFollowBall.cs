using UnityEngine;

public class CameraFollowBall : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 3, -6);
    public float followSpeed = 5f;   // Wie schnell die Kamera der Kugel folgt
    public float rotationSpeed = 3f; // Wie schnell sich die Kamera dreht

    private BallMovement ball;

    void Start()
    {
        if (target != null)
        {
            ball = target.GetComponent<BallMovement>();
            if (ball == null)
                Debug.LogError("BallMovement Script fehlt am Ziel!");
        }
        else
        {
            Debug.LogError("CameraFollowBall: Target nicht gesetzt!");
        }
    }

    void LateUpdate()
    {
        if (ball == null) return;

        // Position sanft folgen
        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

        // Kamera schaut in Richtung Ball-Vorwärts (sanft)
        Vector3 forward = ball.GetForwardDirection();
        Vector3 lookTarget = target.position + forward;

        // Sanft drehen, niemals abrupt
        Quaternion desiredRotation = Quaternion.LookRotation(lookTarget - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSpeed * Time.deltaTime);
    }
}