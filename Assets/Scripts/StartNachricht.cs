using UnityEngine;
using TMPro;

public class StartNachricht : MonoBehaviour
{
    public float sichtZeit = 3f;

    void Start()
    {
        Invoke(nameof(Ausblenden), sichtZeit);
    }

    void Ausblenden()
    {
        gameObject.SetActive(false);
    }
}