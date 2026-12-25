
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigation : MonoBehaviour
{
    public GameObject settingsPanel;

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void GoToGameInformation()
    {
        SceneManager.LoadScene("GameInformation");
    }

    public void ToggleSettings()
    {
        settingsPanel.SetActive(!settingsPanel.activeSelf);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void ToggleMusic(bool isOn)
    {
        PlayerPrefs.SetInt("BGM_On", isOn ? 1 : 0);
        PlayerPrefs.Save();

        ApplyMusicState(isOn);
    }

    public static void ApplyMusicState(bool isOn)
    {
        GameObject musicObj = GameObject.Find("MusicPlayer");
        if (musicObj != null && musicObj.TryGetComponent(out AudioSource bgm))
        {
            bgm.mute = !isOn;
        }
    }

    public void ToggleSound(bool isOn)
    {
        Debug.Log("Sound Effects: " + (isOn ? "ON" : "OFF"));
    }

    public void ToggleMasterAudio(bool isOn)
    {
        AudioListener.volume = isOn ? 1f : 0f;
    }

    public void StartGame()
    {
        SceneManager.LoadScene("MayasOffice");
    }

    public void GoToHome()
    {
        SceneManager.LoadScene("Home");
    }

    public void GoToMayaOffice()
    {
        SceneManager.LoadScene("MayaOffice");
    }
}