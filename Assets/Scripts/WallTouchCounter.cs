using UnityEngine;
using TMPro;

public class WallTouchCounter : MonoBehaviour
{
    public int wallTouches = 0;
    public TextMeshProUGUI counterText;

    void Start()
    {
        UpdateUI();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            wallTouches++;
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        counterText.text = "Wandkontakte: " + wallTouches;
    }
}