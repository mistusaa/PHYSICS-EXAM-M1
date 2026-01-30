using UnityEngine;
using TMPro; // This line is required to use TextMeshPro
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;
    public int lives = 3;

    [Header("UI References")]
    public TMP_Text scoreDisplay; // Changed from Text to TMP_Text
    public TMP_Text livesDisplay; // Changed from Text to TMP_Text
    public GameObject restartButton;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateUI();
        restartButton.SetActive(false);
    }

    [Header("Victory UI")]
public GameObject winTextObject; // Drag your WinText here

public void AddScore(int points)
{
    score += points;
    UpdateUI();

    // Check for Win Condition
    if (score >= 180)
    {
        WinGame();
    }
}

void WinGame()
{
    winTextObject.SetActive(true);    // Show "You Won!"
    restartButton.SetActive(true);    // Show Restart Button
    
    // Optional: Stop the ball from moving
    Time.timeScale = 0; 
}

    public void LoseLife()
    {
        lives--;
        UpdateUI();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    void UpdateUI()
    {
        if (scoreDisplay != null) scoreDisplay.text = "Score: " + score;
        if (livesDisplay != null) livesDisplay.text = "Lives: " + lives;
    }

    [Header("Loss UI")]
public GameObject gameOverTextObject; // Drag your GameOverText here

// Find your existing GameOver() function and update it to look like this:
void GameOver()
{
    Debug.Log("Game Over!");
    
    if (gameOverTextObject != null)
    {
        gameOverTextObject.SetActive(true); // Show "Game Over"
    }

    restartButton.SetActive(true); // Show the restart button
    Time.timeScale = 0; // Freeze the physics
}

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}