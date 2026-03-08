using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerLevelManager : MonoBehaviour
{
    [Header("Spawn & Level Settings")]
    public Transform spawnPoint;         // Level2 Spawn setzen
    public float fallThreshold = -10f;
    public float levelTime = 60f;

    private float timer;
    private CharacterController controller;
    private Rigidbody rb;

    void Start()
    {
        timer = levelTime;
        controller = GetComponent<CharacterController>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Timer runterzählen
        timer -= Time.deltaTime;
        if(timer <= 0f)
        {
            RestartLevel();
        }

        // Fallen aus der Map prüfen
        if(transform.position.y < fallThreshold)
        {
            ResetPlayer();
        }
    }

    private void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        timer = levelTime;
    }

    private void ResetPlayer()
    {
        // Controller kurz deaktivieren
        if(controller != null)
            controller.enabled = false;

        transform.position = spawnPoint.position;
        transform.rotation = spawnPoint.rotation;

        if(controller != null)
            controller.enabled = true;

        // Rigidbody resetten
        if(rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Optional Timer zurücksetzen
        timer = levelTime;
    }

    public void GoToNextLevel(string nextLevelName)
    {
        SceneManager.LoadScene(nextLevelName);
    }
}