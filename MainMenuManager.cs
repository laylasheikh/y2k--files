using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public GameObject howToPlayUI;
    public GameObject settingsUI;
    public GameObject storyUI;
    public Slider sensitivitySlider;
    public string firstSceneName = "LivingRoom";

    void Start()
    {
        sensitivitySlider.value = SettingsManager.MouseSensitivity;
    }

    public void ResumeProgress()
    {
        string lastScene = LevelManager.LastPlayedScene;
        if (lastScene != null)
        {
            SceneManager.LoadScene(lastScene);
        }
        else
        {
            SceneManager.LoadScene("LivingRoom");
        }
    }
    public void StartNewGame()
    {
        SceneManager.LoadScene(firstSceneName);
    }

    public void ReturntoMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void HowToPlay()
    {
        if(howToPlayUI)
            howToPlayUI.SetActive(true);
    }
    public void ExitHowToPlay()
    {
        howToPlayUI.SetActive(false);
    }
    public void Story()
    {
        if(storyUI)
            storyUI.SetActive(true);
    }
    public void ExitStory()
    {
        storyUI.SetActive(false);
    }

    public void ToggleSettings()
    {
        if (settingsUI)
            settingsUI.SetActive(!settingsUI.activeSelf);
    }

    public void SetMouseSensitivity()
    {
        SettingsManager.MouseSensitivity = sensitivitySlider.value;
        Debug.Log("Mouse sensitivity set to: " + sensitivitySlider.value);
    }
}
