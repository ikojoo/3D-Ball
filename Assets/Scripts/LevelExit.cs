using UnityEngine;

public class LevelExit : MonoBehaviour
{
    [Tooltip("Name der Szene, zu der der Spieler teleportiert werden soll.")]
    public string nextLevelName; // z. B. "LEVEL2" oder "LEVEL3"

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            // PlayerLevelManager muss am Player hängen
            other.GetComponent<PlayerLevelManager>().GoToNextLevel(nextLevelName);
        }
    }
}