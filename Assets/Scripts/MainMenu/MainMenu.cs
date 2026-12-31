using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }
    public void MainMenuExit()
    {
        SceneManager.LoadScene(0);
    }
    public void Mute()
    {
        AudioListener.volume = 0f;
    }

    public void Unmute()
    {
        AudioListener.volume = 1f;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
