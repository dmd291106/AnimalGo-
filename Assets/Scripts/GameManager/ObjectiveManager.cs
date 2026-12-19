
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

    [Header("Events")]
    public UnityEvent onObjectiveCompleted;

    public event Action OnProgressChanged;

    private float timer;
    private bool isTracking;

    public LevelData CurrentLevelData => currentLevelData;
    public int CurrentProgress => currentProgress;
    public bool IsCompleted => isCompleted;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        InitializeObjective();
    }

    private void InitializeObjective()
    {
        int levelNumber = 1;

        if (LevelManager.Instance != null)
        {
            levelNumber = LevelManager.Instance.CurrentLevel;
        }

        currentLevelData = Array.Find(
            levels,
            data => data != null &&
                    data.levelNumber == levelNumber
        );

        if (currentLevelData == null)
        {
            Debug.LogError("Level Data not found: " + levelNumber);
            return;
        }

        currentProgress = 0;
        timer = 0f;
        isCompleted = false;
        isTracking = true;

        OnProgressChanged?.Invoke();

        Debug.Log("Level: " + levelNumber);
        Debug.Log("Objective: " +
            currentLevelData.objectiveDescription);
    }

    private void Update()
    {
        if (!isTracking || isCompleted ||
            currentLevelData == null)
            return;

        if (currentLevelData.objectiveType ==
            ObjectiveType.SurviveTime)
        {
            timer += Time.deltaTime;

            while (timer >= 1f && !isCompleted)
            {
                timer -= 1f;
                AddProgress(ObjectiveType.SurviveTime, 1);
            }
        }
    }

    public void AddProgress(ObjectiveType type, int amount = 1)
    {
        if (!isTracking || isCompleted ||
            currentLevelData == null || amount <= 0)
            return;

        if (currentLevelData.objectiveType != type)
            return;

        currentProgress = Mathf.Min(
            currentProgress + amount,
            currentLevelData.targetAmount
        );

        OnProgressChanged?.Invoke();

        if (currentProgress >= currentLevelData.targetAmount)
        {
            CompleteObjective();
        }
    }

    private void CompleteObjective()
    {
        if (isCompleted)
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

    public void StopTracking()
    {
        isTracking = false;
    }

    public void ResumeTracking()
    {
        if (!isCompleted && currentLevelData != null)
            isTracking = true;
    }

    [ContextMenu("Test Add Progress")]
    private void TestAddProgress()
    {
        if (Application.isPlaying && currentLevelData != null)
        {
            AddProgress(currentLevelData.objectiveType, 1);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
