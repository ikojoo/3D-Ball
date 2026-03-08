using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverManager : MonoBehaviour
{
    [Header("Player Settings")]
    public GameObject player;            // Dein Ball / Player
    public Transform spawnPoint;         // Startposition für Reset
    public float fallThreshold = -10f;   // Y-Wert, unter dem Reset/GameOver ausgelöst wird

    [Header("Level Settings")]
    public float levelTime = 60f;        // Zeitlimit pro Level
    public string nextLevelName;         // Nächste Szene, falls Exit erreicht

    [Header("UI Elements")]
    public GameObject gameOverPanel;     // Canvas oder Panel für GameOver Text
    public Text timerText;               // Optional: Timer-Anzeige

    private Rigidbody rb;
    private float timer;
    private bool isGameOver = false;

    void Start()
    {
        rb = player.GetComponent<Rigidbody>();
        timer = levelTime;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);  // Panel verstecken
    }

    void Update()
    {
        if (isGameOver) return;

        // Timer runterzählen
        timer -= Time.deltaTime;
        if (timerText != null)
            timerText.text = $"Time: {Mathf.Ceil(timer)}";

        if (timer <= 0f)
        {
            TriggerGameOver();
        }

        // Fallen aus der Map prüfen
        if (player.transform.position.y < fallThreshold)
        {
            TriggerGameOver();
        }
    }

    // Spieler berührt Exit
    public void TriggerLevelExit()
    {
        SceneManager.LoadScene(nextLevelName);
    }

    // GameOver auslösen
    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        Debug.Log("GAME OVER");

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // Rigidbody stoppen
        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Optional: nach 2 Sekunden Level neu starten
        Invoke(nameof(RestartLevel), 2f);
    }

    private void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Spieler zurücksetzen (falls du Reset statt GameOver willst)
    public void ResetPlayerToSpawn()
    {
        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        player.transform.position = spawnPoint.position;
        player.transform.rotation = spawnPoint.rotation;

        timer = levelTime;
        isGameOver = false;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }
}