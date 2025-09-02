using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    // References to Text UI elements
    public Text currentScoreText;
    public Text bestScoreText;

    private int currentScore = 0;
    private int bestScore = 0;

    void Start()
    {
        // Load the best score from PlayerPrefs
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
        // Display the best score on the start screen
        if (bestScoreText != null)
        {
            bestScoreText.text = "Best Score: " + bestScore.ToString();
        }
    }

    void Update()
    {
        // Update the current score display during gameplay (GameScene)
        if (currentScoreText != null)
        {
            currentScoreText.text = "Score: " + currentScore.ToString();
        }
    }

    public void AddScore(int points)
    {
        // Add points to the current score
        currentScore += points;

        // Update the best score if the current score is higher
        if (currentScore > bestScore)
        {
            bestScore = currentScore;
            // Save the new best score in PlayerPrefs
            PlayerPrefs.SetInt("BestScore", bestScore);
        }
    }

    public void ResetScore()
    {
        // Reset the current score (for new games)
        currentScore = 0;
    }
}
