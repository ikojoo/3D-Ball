using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallMovement : MonoBehaviour
{
    public float moveForce = 10f;
    public Transform cameraTransform;

    private Rigidbody rb;
    private Vector3 lastForward = Vector3.forward;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 move = camForward * v + camRight * h;

        if (move.magnitude > 0.1f && Vector3.Dot(move, transform.forward) > 0)
        {
            lastForward = move.normalized;
        }

        rb.AddForce(move * moveForce);
    }

    public Vector3 GetForwardDirection()
    {
        return lastForward;
    }

    public float GetVelocity()
    {
        return rb.linearVelocity.magnitude;
    }
}