using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody))]
public class BallPlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    [Header("Level / Reset Settings")]
    public Transform spawnPoint;
    public float fallThreshold = -10f;
    public float levelTime = 60f;

    private Rigidbody rb;
    private float timer;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        timer = levelTime;
    }

    void Update()
    {
        // ⏱ Timer runterzählen
        timer -= Time.deltaTime;
        if(timer <= 0f)
        {
            RestartLevel();
        }

        // 🌌 Fallen aus der Map prüfen
        if(transform.position.y < fallThreshold)
        {
            ResetPlayer();
        }

        // ⬆ Springen
        if(Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        // 🔄 Ballbewegung (einfaches Rollsystem)
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(moveX, 0, moveZ) * moveSpeed;
        rb.AddForce(move, ForceMode.Force);
    }

    private bool IsGrounded()
    {
        // Prüft, ob der Ball den Boden berührt (abstand ca. Radius)
        return Physics.Raycast(transform.position, Vector3.down, 0.51f);
    }

    private void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        timer = levelTime; // Timer zurücksetzen
    }

    private void ResetPlayer()
    {
        transform.position = spawnPoint.position;
        transform.rotation = spawnPoint.rotation;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        timer = levelTime; // Optional: Timer beim Fallen zurücksetzen
    }

    // LevelExit-Aufruf
    public void GoToNextLevel(string nextLevelName)
    {
        SceneManager.LoadScene(nextLevelName);
    }
}