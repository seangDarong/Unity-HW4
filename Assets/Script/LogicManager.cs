using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class LogicManager : MonoBehaviour
{
    public int PlayerScore;
    public Text scoreText;
    public GameObject gameOverScreen;
    public AudioSource gameOverSound;
    

    [ContextMenu("Increase Score ")]
    public void addScore()
    {
        PlayerScore += 1;
        scoreText.text = PlayerScore.ToString();
    }

    public void restartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver()
    {
        gameOverSound.Play();
        gameOverScreen.SetActive(true);
        Time.timeScale = 0f;
    }
}
