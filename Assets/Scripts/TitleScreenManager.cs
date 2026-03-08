using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreenManager : MonoBehaviour
{
    public GameObject optionsPanel;

    // Name deiner ersten Level Scene
    public string firstLevel = "LEVEL1";

    // START BUTTON
    public void StartGame()
    {
        SceneManager.LoadScene(firstLevel);
    }

    // OPTIONS MENÜ ÖFFNEN
    public void OpenOptions()
    {
        optionsPanel.SetActive(true);
    }

    // OPTIONS MENÜ SCHLIESSEN
    public void CloseOptions()
    {
        optionsPanel.SetActive(false);
    }

    // VOLUME SLIDER
    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
    }

    // FULLSCREEN TOGGLE
    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    // QUIT BUTTON
    public void QuitGame()
    {
        Application.Quit();

        // funktioniert im Unity Editor
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}