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
    public GameObject tutorialUI;
    private const string HideTutorialKey = "HideTutorialOnRestart";
    void Start()
    {
        // Ensure UI is hidden at the start of the game
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false);
        }
        if (PlayerPrefs.GetInt(HideTutorialKey, 0) == 1 && tutorialUI != null)
        {
            tutorialUI.SetActive(false);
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
        PlayerPrefs.SetInt(HideTutorialKey, 1);
        PlayerPrefs.Save();
        if (tutorialUI != null)
        {
            tutorialUI.SetActive(false); //make tutorial go poof after you lose once
        }
        
        Time.timeScale = 1f; 

      
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); //current scebe 
    }
    public void QuitGame()
    {

        
        Application.Quit(); //ctrl alt del :))

        // If we are testing inside the Unity Editor, stop Play Mode so it feels like it quit
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    public void DisplayMessage()
    {
        if (messageTextUI != null)
        {
            
            messageTextUI.gameObject.SetActive(true); //if hidden, not hidden anymore

           
            messageTextUI.text = messageToShow; //show me text
        }
    }
    }