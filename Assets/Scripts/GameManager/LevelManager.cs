using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    public const int EndlessLevel = 0;

    [Header("Level Settings")]
    [SerializeField] private int totalLevels = 5;
    [SerializeField] private string gameplayScene = "Gameplay";
    [SerializeField] private string homeScene = "Home";

    public int HighestUnlockedLevel { get; private set; }
    public int HighestCompletedLevel { get; private set; }
    public int CurrentLevel { get; private set; }

    // Kiểm tra chế độ Endless
    public bool IsEndlessMode => CurrentLevel == EndlessLevel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        HighestUnlockedLevel =
            PlayerPrefs.GetInt("HighestUnlockedLevel", 1);

        HighestCompletedLevel =
            PlayerPrefs.GetInt("HighestCompletedLevel", 0);

        CurrentLevel =
            PlayerPrefs.GetInt("CurrentLevel", 1);
    }

    // =========================
    // CHECK LEVEL
    // =========================

    public bool IsUnlocked(int level)
    {
        // Endless luôn mở khóa
        if (level == EndlessLevel)
            return true;

        return level >= 1 &&
               level <= totalLevels &&
               level <= HighestUnlockedLevel;
    }

    public bool IsCompleted(int level)
    {
        // Endless không có trạng thái hoàn thành
        if (level == EndlessLevel)
            return false;

        return level >= 1 &&
               level <= totalLevels &&
               level <= HighestCompletedLevel;
    }

    // =========================
    // LOAD LEVEL
    // =========================

    public void LoadLevel(int level)
    {
        if (!IsUnlocked(level))
            return;

        if (IsSceneLoading())
            return;

        CurrentLevel = level;

        PlayerPrefs.SetInt("CurrentLevel", level);
        PlayerPrefs.Save();

        if (IsEndlessMode)
        {
            Debug.Log("[LevelManager] Starting Endless Mode");
        }
        else
        {
            Debug.Log("[LevelManager] Starting Level " + level);
        }

        LoadSceneWithLoading(gameplayScene);
    }

    // =========================
    // LOAD ENDLESS MODE
    // =========================

    public void LoadEndlessMode()
    {
        LoadLevel(EndlessLevel);
    }

    public void PlayCurrentLevel()
    {
        LoadLevel(CurrentLevel);
    }

    // =========================
    // RESTART LEVEL
    // =========================

    public void RestartLevel()
    {
        // Giữ nguyên chế độ hiện tại
        LoadLevel(CurrentLevel);
    }

    // =========================
    // NEXT LEVEL
    // =========================

    public void NextLevel()
    {
        // Endless không có Level tiếp theo
        if (IsEndlessMode)
        {
            RestartLevel();
            return;
        }

        if (CurrentLevel >= totalLevels)
        {
            ReturnHome();
            return;
        }

        int nextLevel = CurrentLevel + 1;

        if (IsUnlocked(nextLevel))
        {
            LoadLevel(nextLevel);
        }
    }

    // =========================
    // COMPLETE LEVEL
    // =========================

    public void CompleteLevel()
    {
        // Endless không được tính hoàn thành Level
        if (IsEndlessMode)
            return;

        if (CurrentLevel < 1 || CurrentLevel > totalLevels)
            return;

        HighestCompletedLevel = Mathf.Max(
            HighestCompletedLevel,
            CurrentLevel
        );

        HighestUnlockedLevel = Mathf.Clamp(
            Mathf.Max(
                HighestUnlockedLevel,
                CurrentLevel + 1
            ),
            1,
            totalLevels
        );

        PlayerPrefs.SetInt(
            "HighestCompletedLevel",
            HighestCompletedLevel
        );

        PlayerPrefs.SetInt(
            "HighestUnlockedLevel",
            HighestUnlockedLevel
        );

        PlayerPrefs.Save();
    }

    // =========================
    // RETURN HOME
    // =========================

    public void ReturnHome()
    {
        if (IsSceneLoading())
            return;

        LoadSceneWithLoading(homeScene);
    }

    // =========================
    // LOADING SYSTEM
    // =========================

    private bool IsSceneLoading()
    {
        return LoadingManager.Instance != null &&
               LoadingManager.Instance.IsLoading;
    }

    private void LoadSceneWithLoading(string sceneName)
    {
        if (IsSceneLoading())
            return;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                "[LevelManager] Scene not found: " + sceneName
            );

            return;
        }

        if (LoadingManager.Instance != null)
        {
            LoadingManager.Instance.LoadScene(sceneName);
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }
    }

    // =========================
    // RESET PROGRESS
    // =========================

    [ContextMenu("Reset Level Progress")]
    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey("HighestUnlockedLevel");
        PlayerPrefs.DeleteKey("HighestCompletedLevel");
        PlayerPrefs.DeleteKey("CurrentLevel");

        PlayerPrefs.Save();

        HighestUnlockedLevel = 1;
        HighestCompletedLevel = 0;
        CurrentLevel = 1;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}