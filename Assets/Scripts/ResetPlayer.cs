using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetPlayer : MonoBehaviour
{
    public Transform spawnPoint;
    private Rigidbody rb;
    private CharacterController controller;
    public float fallThreshold = -10f;
    public float levelTime = 60f;
    private float timer;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<CharacterController>();
        timer = levelTime;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
            RestartLevel();

        if (transform.position.y < fallThreshold)
            ResetPlayerToSpawn();
    }

    private void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        timer = levelTime;
    }

    private void ResetPlayerToSpawn()
    {
        if (controller != null)
            controller.enabled = false;

        transform.position = spawnPoint.position;
        transform.rotation = spawnPoint.rotation;

        if (controller != null)
            controller.enabled = true;

        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.Sleep();
            rb.WakeUp();
        }

        timer = levelTime;
    }
}