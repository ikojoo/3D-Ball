using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Musik überlebt Szenenwechsel
        }
        else
        {
            Destroy(gameObject); // Verhindert doppelte Musik
        }
    }
}