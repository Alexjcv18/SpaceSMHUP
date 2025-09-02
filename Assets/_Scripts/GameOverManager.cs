using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    // Function to restart the game
    public void RestartGame()
    {
        SceneManager.LoadScene("__Scene_0"); // Replace "GameScene" with the name of your game scene
    }

    public void MainScreen()
    {
        SceneManager.LoadScene("__Main"); // Replace "GameScene" with the name of your Start Screen scene
    }
    // Function to quit the game
    public void QuitGame()
    {
        Application.Quit();
    }
}