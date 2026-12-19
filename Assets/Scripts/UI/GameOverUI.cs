
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameOverUI : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject gameOverPanel;
    public GameObject overlay;
    public GameObject settingPanel;

    [Header("Text References")]
    public TMP_Text yourScoreText;
    public TMP_Text bestScoreText;
    public TMP_Text collectedCoinText;

    [Header("Button References")]
    public Button retryButton;
    public Button homeButton;

    [Header("Game Over Settings")]
    public float showDelay = 1.2f;
    public string homeSceneName = "Home";

    private bool isShowing = false;

    private void Start()
    {
        gameOverPanel.SetActive(false);

        retryButton.onClick.AddListener(Retry);
        homeButton.onClick.AddListener(GoHome);
    }

    public void ShowGameOver()
    {
        if (isShowing) return;

        isShowing = true;
        StartCoroutine(GameOverRoutine());
    }

    private IEnumerator GameOverRoutine()
    {
        // Lấy dữ liệu của lượt chơi
        int score = 0;
        int coins = 0;

        if (RunStats.Instance != null)
        {
            score = RunStats.Instance.Score;
            coins = RunStats.Instance.Coins;
        }

        // Kiểm tra và lưu Best Score
        // Lưu dữ liệu người chơi
        PlayerData.AddCoins(coins);
        PlayerData.UpdateBestScore(score);

        int bestScore = PlayerData.BestScore;
        Debug.Log("Total Coins: " + PlayerData.TotalCoins);

        // Cập nhật nội dung UI
        yourScoreText.text = score.ToString();
        bestScoreText.text = bestScore.ToString();
        collectedCoinText.text = coins.ToString();

        // Chờ animation Die
        yield return new WaitForSecondsRealtime(showDelay);

        // Đóng Settings nếu đang mở
        if (settingPanel != null)
        {
            settingPanel.SetActive(false);
        }

        // Hiển thị Game Over
        overlay.SetActive(true);
        gameOverPanel.SetActive(true);

        // Dừng gameplay
        Time.timeScale = 0f;
    }

    public void Retry()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void GoHome()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(homeSceneName);
    }
}
