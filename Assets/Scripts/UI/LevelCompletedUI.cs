using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelCompletedUI : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject levelCompletedPanel;
    public GameObject overlay;
    public GameObject settingPanel;
    public GameObject hud;

    [Header("Text References")]
    public TMP_Text yourScoreText;
    public TMP_Text bestScoreText;
    public TMP_Text collectedCoinText;

    [Header("Button References")]
    public Button continueButton;
    public Button homeButton;

    private bool isShowing = false;
    private bool isLoading = false;

    private void Start()
    {
        levelCompletedPanel.SetActive(false);

        continueButton.onClick.AddListener(ContinueLevel);
        homeButton.onClick.AddListener(GoHome);
    }

    // =========================
    // SHOW LEVEL COMPLETED
    // =========================

    public void ShowLevelCompleted()
    {
        // Ngăn hiển thị và cộng thưởng nhiều lần
        if (isShowing)
            return;

        RunStats stats = RunStats.Instance;

        // Không hiển thị nếu Player đã thua
        if (stats != null &&
            stats.player != null &&
            stats.player.isGameOver)
            return;

        isShowing = true;

        int score = 0;
        int coins = 0;

        // Lấy dữ liệu lượt chơi
        if (stats != null)
        {
            if (stats.player != null)
            {
                stats.player.CompleteLevel();
            }

            score = stats.Score;
            coins = stats.Coins;
        }

        // Lưu dữ liệu người chơi
        PlayerData.AddCoins(coins);
        PlayerData.UpdateBestScore(score);

        int bestScore = PlayerData.BestScore;

        // Cập nhật UI
        yourScoreText.text = score.ToString();
        bestScoreText.text = bestScore.ToString();
        collectedCoinText.text = coins.ToString();

        // Đóng Settings
        if (settingPanel != null)
        {
            settingPanel.SetActive(false);
        }

        // Ẩn HUD
        if (hud != null)
        {
            hud.SetActive(false);
        }

        // Hiển thị popup
        overlay.SetActive(true);
        levelCompletedPanel.SetActive(true);

        // Phát âm thanh hoàn thành Level
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayLevelCompleted();
        }

        // Dừng Gameplay
        Time.timeScale = 0f;

        Debug.Log("[LevelCompleted] Score: " + score);
        Debug.Log("[LevelCompleted] Coins: " + coins);
        Debug.Log("[LevelCompleted] Best Score: " + bestScore);
        Debug.Log("[LevelCompleted] Total Coins: " +
                  PlayerData.TotalCoins);
    }

    // =========================
    // CONTINUE LEVEL
    // =========================

    public void ContinueLevel()
    {
        if (isLoading || !isShowing)
            return;

        if (LevelManager.Instance == null)
        {
            Debug.LogError("LevelManager not found!");
            return;
        }

        isLoading = true;

        Time.timeScale = 1f;

        int nextLevel =
            LevelManager.Instance.CurrentLevel + 1;

        if (LevelManager.Instance.IsUnlocked(nextLevel))
        {
            LevelManager.Instance.LoadLevel(nextLevel);
        }
        else
        {
            // Đã hoàn thành level cuối cùng
            LevelManager.Instance.ReturnHome();
        }
    }

    // =========================
    // RETURN HOME
    // =========================

    public void GoHome()
    {
        if (isLoading || !isShowing)
            return;

        if (LevelManager.Instance == null)
        {
            Debug.LogError("LevelManager not found!");
            return;
        }

        isLoading = true;

        Time.timeScale = 1f;

        LevelManager.Instance.ReturnHome();
    }

    private void OnDestroy()
    {
        if (continueButton != null)
        {
            continueButton.onClick.RemoveListener(
                ContinueLevel
            );
        }

        if (homeButton != null)
        {
            homeButton.onClick.RemoveListener(
                GoHome
            );
        }
    }
}