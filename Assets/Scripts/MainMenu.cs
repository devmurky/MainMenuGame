using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject settingsPanel;

    public void Play()
    {
        if (SceneManager.sceneCountInBuildSettings > 1)
            SceneManager.LoadScene(1);
        else
            Debug.Log("Play pressed (oyun sahnesi henuz yok)");
    }

    public void ToggleSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(!settingsPanel.activeSelf);
    }

    public void Quit()
    {
        Debug.Log("Quit pressed");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
