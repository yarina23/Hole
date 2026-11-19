using UnityEngine;
using TMPro; 
public class ScoreManager : MonoBehaviour
{
    public TMP_Text scoreText;
        public int currentScore;
    public TMP_Text finalScoreText;
    public TMP_Text highScoreText2;
   public void ChangeScore(int points)
    {
        currentScore += points;
        if (scoreText != null)
        {

            scoreText.text = currentScore.ToString();
        }
    }
    public void HighscoreUpdate()
    {
        int savedHighScore = PlayerPrefs.GetInt("SavedHighscore", 0);

        if (currentScore > savedHighScore)
        {
            savedHighScore = currentScore;
            PlayerPrefs.SetInt("SavedHighscore", savedHighScore);
            PlayerPrefs.Save();
        }

        if (finalScoreText != null)
        {
            finalScoreText.text = currentScore.ToString();
        }

        if (highScoreText2 != null)
        {
            highScoreText2.text = savedHighScore.ToString();
        }
    }
}
