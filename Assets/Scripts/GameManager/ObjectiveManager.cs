using UnityEngine;
using UnityEngine.Events;
using System;

public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance { get; private set; }

    [Header("Level Data")]
    [SerializeField] private LevelData[] levels;

    [Header("Runtime Information")]
    [SerializeField] private LevelData currentLevelData;
    [SerializeField] private int currentProgress;
    [SerializeField] private bool isCompleted;
    [SerializeField] private bool isEndlessMode;

    [Header("Events")]
    public UnityEvent onObjectiveCompleted;

    public event Action OnProgressChanged;

    private float timer;
    private bool isTracking;

    public LevelData CurrentLevelData => currentLevelData;
    public int CurrentProgress => currentProgress;
    public bool IsCompleted => isCompleted;
    public bool IsEndlessMode => isEndlessMode;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        InitializeObjective();
    }

    // =========================
    // INITIALIZE OBJECTIVE
    // =========================

    private void InitializeObjective()
    {
        int levelNumber = 1;

        if (LevelManager.Instance != null)
        {
            levelNumber = LevelManager.Instance.CurrentLevel;
        }

        // Reset dữ liệu nhiệm vụ
        currentLevelData = null;
        currentProgress = 0;
        timer = 0f;
        isCompleted = false;
        isTracking = false;

        // Kiểm tra chế độ Endless
        isEndlessMode =
            levelNumber == LevelManager.EndlessLevel;

        // Endless không có nhiệm vụ
        if (isEndlessMode)
        {
            OnProgressChanged?.Invoke();

            Debug.Log(
                "[ObjectiveManager] Endless Mode - No Objective"
            );

            return;
        }

        // Tìm dữ liệu Level thông thường
        currentLevelData = Array.Find(
            levels,
            data => data != null &&
                    data.levelNumber == levelNumber
        );

        if (currentLevelData == null)
        {
            Debug.LogError(
                "Level Data not found: " + levelNumber
            );

            return;
        }

        isTracking = true;

        OnProgressChanged?.Invoke();

        Debug.Log("Level: " + levelNumber);

        Debug.Log(
            "Objective: " +
            currentLevelData.objectiveDescription
        );
    }

    // =========================
    // UPDATE SURVIVE TIMER
    // =========================

    private void Update()
    {
        if (isEndlessMode ||
            !isTracking ||
            isCompleted ||
            currentLevelData == null)
            return;

        if (currentLevelData.objectiveType ==
            ObjectiveType.SurviveTime)
        {
            timer += Time.deltaTime;

            while (timer >= 1f &&
                   !isCompleted &&
                   isTracking)
            {
                timer -= 1f;

                AddProgress(
                    ObjectiveType.SurviveTime,
                    1
                );
            }
        }
    }

    // =========================
    // ADD OBJECTIVE PROGRESS
    // =========================

    public void AddProgress(
        ObjectiveType type,
        int amount = 1)
    {
        // Endless không tính tiến độ nhiệm vụ
        if (isEndlessMode ||
            !isTracking ||
            isCompleted ||
            currentLevelData == null ||
            amount <= 0)
            return;

        if (currentLevelData.objectiveType != type)
            return;

        currentProgress = Mathf.Min(
            currentProgress + amount,
            currentLevelData.targetAmount
        );

        OnProgressChanged?.Invoke();

        if (currentProgress >=
            currentLevelData.targetAmount)
        {
            CompleteObjective();
        }
    }

    // =========================
    // COMPLETE OBJECTIVE
    // =========================

    private void CompleteObjective()
    {
        // Endless không thể hoàn thành nhiệm vụ
        if (isEndlessMode ||
            isCompleted ||
            currentLevelData == null)
            return;

        isCompleted = true;
        isTracking = false;

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.CompleteLevel();
        }

        Debug.Log("LEVEL COMPLETED!");

        onObjectiveCompleted?.Invoke();
    }

    // =========================
    // STOP TRACKING
    // =========================

    public void StopTracking()
    {
        isTracking = false;
    }

    // =========================
    // RESUME TRACKING
    // =========================

    public void ResumeTracking()
    {
        if (isEndlessMode)
            return;

        if (!isCompleted &&
            currentLevelData != null)
        {
            isTracking = true;
        }
    }

    // =========================
    // TEST OBJECTIVE
    // =========================

    [ContextMenu("Test Add Progress")]
    private void TestAddProgress()
    {
        if (Application.isPlaying &&
            !isEndlessMode &&
            currentLevelData != null)
        {
            AddProgress(
                currentLevelData.objectiveType,
                1
            );
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}