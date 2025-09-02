using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    public void StartTheGame()
    {
        SceneManager.LoadScene("__Scene_0"); // Replace "GameScene" with the name of your game scene
    }
}