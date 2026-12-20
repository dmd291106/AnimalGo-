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
    private bool isLoading = false;

    private bool IsEndlessMode =>
        LevelManager.Instance != null &&
        LevelManager.Instance.IsEndlessMode;

    private void Start()
    {
        gameOverPanel.SetActive(false);

        retryButton.onClick.AddListener(Retry);
        homeButton.onClick.AddListener(GoHome);
    }

    // =========================
    // SHOW GAME OVER
    // =========================

    public void ShowGameOver()
    {
        if (isShowing)
            return;

        isShowing = true;

        StartCoroutine(GameOverRoutine());
    }

    // =========================
    // GAME OVER ROUTINE
    // =========================

    private IEnumerator GameOverRoutine()
    {
        int score = 0;
        int coins = 0;

        bool isEndless = IsEndlessMode;

        // Lấy dữ liệu lượt chơi
        if (RunStats.Instance != null)
        {
            score = RunStats.Instance.Score;
            coins = RunStats.Instance.Coins;
        }

        // Cộng Coins vào tài khoản
        PlayerData.AddCoins(coins);

        // Lưu Best Score theo chế độ
        PlayerData.UpdateBestScore(
            score,
            isEndless
        );

        // Lấy Best Score theo chế độ
        int bestScore =
            PlayerData.GetBestScore(isEndless);

        // Cập nhật nội dung UI
        yourScoreText.text = score.ToString();
        bestScoreText.text = bestScore.ToString();
        collectedCoinText.text = coins.ToString();

        // Debug thông tin lượt chơi
        Debug.Log(
            "[GameOver] Mode: " +
            (isEndless ? "ENDLESS" : "LEVEL")
        );

        Debug.Log("[GameOver] Score: " + score);

        Debug.Log(
            "[GameOver] Best Score: " + bestScore
        );

        Debug.Log("[GameOver] Coins: " + coins);

        Debug.Log(
            "[GameOver] Total Coins: " +
            PlayerData.TotalCoins
        );

        // Chờ animation Die và SFX Death
        yield return new WaitForSecondsRealtime(
            showDelay
        );

        // Đóng Settings nếu đang mở
        if (settingPanel != null)
        {
            settingPanel.SetActive(false);
        }

        // Hiển thị Game Over
        overlay.SetActive(true);
        gameOverPanel.SetActive(true);

        // Phát âm thanh Game Over
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayGameOver();
        }

        // Dừng Gameplay
        Time.timeScale = 0f;
    }

    // =========================
    // RETRY
    // =========================

    public void Retry()
    {
        if (isLoading || !isShowing)
            return;

        if (LoadingManager.Instance != null &&
            LoadingManager.Instance.IsLoading)
            return;

        isLoading = true;

        Time.timeScale = 1f;

        // Chơi lại đúng chế độ hiện tại
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.RestartLevel();
        }
        else
        {
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().name
            );
        }
    }

    // =========================
    // RETURN HOME
    // =========================

    public void GoHome()
    {
        if (isLoading || !isShowing)
            return;

        if (LoadingManager.Instance != null &&
            LoadingManager.Instance.IsLoading)
            return;

        isLoading = true;

        Time.timeScale = 1f;

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.ReturnHome();
        }
        else
        {
            SceneManager.LoadScene(homeSceneName);
        }
    }

    // =========================
    // CLEANUP
    // =========================

    private void OnDestroy()
    {
        if (retryButton != null)
        {
            retryButton.onClick.RemoveListener(Retry);
        }

        if (homeButton != null)
        {
            homeButton.onClick.RemoveListener(GoHome);
        }
    }
}