using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD")]
    public Slider healthBar;
    public TMP_Text goldText, scoreText, waveText, restText;

    [Header("Panels")]
    public GameObject pausePanel, shopPanel, endPanel;
    public TMP_Text endTitle, endScoreText;

    void Awake() { Instance = this; }

    void Start()
    {
        var hp = PlayerController.Instance.health;
        hp.OnChanged += (cur, max) => { healthBar.maxValue = max; healthBar.value = cur; };
        healthBar.maxValue = hp.maxHealth; healthBar.value = hp.Current;
        pausePanel.SetActive(false); shopPanel.SetActive(false); endPanel.SetActive(false);
    }

    void Update()
    {
        var gm = GameManager.Instance;
        goldText.text  = "Vàng: " + gm.Gold;
        scoreText.text = "Điểm: " + gm.Score;
        waveText.text  = "Đợt: " + gm.Wave + "/10";
        restText.text  = WaveManager.Resting ? "Đợt tiếp theo sau: " + Mathf.CeilToInt(WaveManager.RestRemaining) + "s" : "";
    }

    public void ShowPause(bool on) { pausePanel.SetActive(on); }
    public void ShowShop(bool on)  { shopPanel.SetActive(on); }

    public void ShowEnd(bool win)
    {
        shopPanel.SetActive(false);
        endPanel.SetActive(true);
        endTitle.text = win ? "CHIẾN THẮNG!" : "GAME OVER";
        endScoreText.text = "Điểm: " + GameManager.Instance.Score + "\nĐiểm cao nhất: " + GameManager.Instance.HighScore;
    }

    // Nối với Button OnClick
    public void OnRestart() { GameManager.Instance.Restart(); }
    public void OnResume()  { GameManager.Instance.TogglePause(); }
    public void OnMenu()    { GameManager.Instance.ToMenu(); }
}
