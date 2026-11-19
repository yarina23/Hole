using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Manager : MonoBehaviour
{
    public GameObject respawnPoint;
    public GameObject player;
    public GameObject gameOverUI;

    public TMP_Text messageTextUI; 
    public ScoreManager scoreManager;
    [TextArea]
    public string messageToShow = "You're asking too much of me :)))";
    void Start()
    {
        // Ensure UI is hidden at the start of the game
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false);
        }
    }

    public void GameOver()
    {
        // Activates the game over UI
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
            scoreManager.HighscoreUpdate();
        }

        // Deactivates the player object
        if (player != null)
        {
            player.SetActive(false);
        }
    }

    public void RestartGame()
    {
        // 1. CRITICAL: Unfreeze time in case it was paused on death
        Time.timeScale = 1f;

        // 2. Reloads the active scene safely
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void QuitGame()
    {

        // Closes the built game (.exe)
        Application.Quit();

        // If we are testing inside the Unity Editor, stop Play Mode so it feels like it quit
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    public void DisplayMessage()
    {
        if (messageTextUI != null)
        {
            // Turn the text object on if it was hidden
            messageTextUI.gameObject.SetActive(true);

            // Set the words
            messageTextUI.text = messageToShow;
        }
    }
    }