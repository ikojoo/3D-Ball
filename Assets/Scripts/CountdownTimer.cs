using UnityEngine;
using TMPro; // TextMeshPro

public class CountdownTimer : MonoBehaviour
{
    [Header("Timer Einstellungen")]
    public float startTime = 10f; // Sekunden
    private float timer;
    private bool running = false;

    [Header("UI")]
    public TMP_Text timerText; // TMP-Text-Feld zuweisen

    void Start()
    {
        ResetTimer();
        StartTimer();
    }

    void Update()
    {
        if (running)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                timer = 0f;
                running = false;
                TimerFinished();
            }

            // UI aktualisieren
            if (timerText != null)
                timerText.text = Mathf.Ceil(timer).ToString();
        }
    }

    public void StartTimer() => running = true;
    public void StopTimer() => running = false;
    public void ResetTimer() => timer = startTime;

    void TimerFinished()
    {
        Debug.Log("Timer ist fertig!");
    }
}