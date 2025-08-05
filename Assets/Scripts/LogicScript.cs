using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public Text scoreText; // UI Text to display the score
    public GameObject gameOverPanel; // Panel to show when the game is over

    public void addScore(int scoreIncrement)
    {
        playerScore += scoreIncrement;
        scoreText.text = playerScore.ToString();
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reload the current scene to restart the game
    }

    public void quitGame()
    {
        
        gameOverPanel.SetActive(true); // Show the game over panel
    }
    

} 
