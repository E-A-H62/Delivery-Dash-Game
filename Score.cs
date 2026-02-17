// reference: https://www.reddit.com/r/Unity3D/comments/6rdt3b/high_score_system_using_playerprefs_c/

using UnityEngine;
using TMPro;

/* This script is used to display the final score of the game */
public class Score : MonoBehaviour
{
    [SerializeField] TMP_Text finalScoreText;
    /* The final score of the game */
    int finalScore;

    /* This function is used to display the final score of the game */
    public void showScore()
    {
        /* Get the final score of the game from the PlayerPrefs */
        finalScore = PlayerPrefs.GetInt("Score", 0);
        Debug.Log("Final score: " + finalScore);
        /* Display the final score of the game */
        finalScoreText.text = "Final score: " + finalScore;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        showScore();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
