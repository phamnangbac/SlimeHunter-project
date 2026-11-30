using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Playing, Paused, Over }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState State { get; private set; } = GameState.Playing;
    public int Score { get; private set; }
    public int Gold { get; private set; }
    public int Wave { get; private set; }
    public int HighScore { get; private set; }

    float startTime;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        EnemyAI.AliveCount = 0;
        HighScore = PlayerPrefs.GetInt("HighScore", 0);
        startTime = Time.time;
    }

    void Update()
    {
        if (State != GameState.Over && Input.GetKeyDown(KeyCode.Escape))
            TogglePause();
    }

    public void AddScore(int amount) { Score += amount; }
    public void AddGold(int amount)  { Gold += amount; }
    public void SetWave(int w)       { Wave = w; }

    public bool SpendGold(int amount)
    {
        if (Gold < amount) return false;
        Gold -= amount;
        return true;
    }

    public void TogglePause()
    {
        if (State == GameState.Playing) { State = GameState.Paused; Time.timeScale = 0f; UIManager.Instance?.ShowPause(true); }
        else if (State == GameState.Paused) { State = GameState.Playing; Time.timeScale = 1f; UIManager.Instance?.ShowPause(false); }
    }

    public void GameOver(bool win)
    {
        if (State == GameState.Over) return;
        State = GameState.Over;

        // Thưởng theo thời gian sống sót
        Score += Mathf.RoundToInt(Time.time - startTime);

        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt("HighScore", HighScore);
            PlayerPrefs.Save();
        }
        Time.timeScale = 0f;
        UIManager.Instance?.ShowEnd(win);
    }

    public void Restart() { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
    public void ToMenu()  { SceneManager.LoadScene("MainMenu"); }
}
