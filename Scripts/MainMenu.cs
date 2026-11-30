using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    public TMP_Text highScoreText;
    public string gameScene = "GameScene";

    void Start()
    {
        if (highScoreText != null)
            highScoreText.text = "Điểm cao nhất: " + PlayerPrefs.GetInt("HighScore", 0);
    }

    public void Play() { SceneManager.LoadScene(gameScene); }
    public void Quit() { Application.Quit(); }
}
