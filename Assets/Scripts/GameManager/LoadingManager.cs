
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LoadingManager : MonoBehaviour
{
    public static LoadingManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Image progressFill;
    [SerializeField] private RectTransform progressBar;
    [SerializeField] private RectTransform hedgehogIcon;
    [SerializeField] private TMP_Text loadingText;
    [SerializeField] private TMP_Text tipText;

    [Header("Loading Settings")]
    [SerializeField] private float minimumLoadingTime = 1.5f;
    [SerializeField] private float progressSpeed = 1.5f;

    [Header("Hedgehog Position")]
    [SerializeField] private float heightOffset = 105f;
    [SerializeField] private float startOffset = 8f;
    [SerializeField] private float endOffset = 8f;

    [Header("Hedgehog Animation")]
    [SerializeField] private float bounceHeight = 8f;
    [SerializeField] private float bounceSpeed = 12f;
    [SerializeField] private float rotationAmount = 4f;

    [Header("Game Tips")]
    [SerializeField]
    private string[] tips =
    {
        "Swipe left or right to change lanes!",
        "Swipe up to jump over obstacles!",
        "Swipe down to slide under obstacles!",
        "Use Shield to block an obstacle!",
        "Use Magnet to collect nearby coins!",
        "Upgrade boosters to increase their power!",
        "Complete objectives to unlock new levels!",
        "Claim your daily reward every day!"
    };

    private bool isLoading;
    private float displayedProgress;
    private float animationTime;
    private int lastPercent = -1;
    private int lastTipIndex = -1;

    public bool IsLoading => isLoading;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
    }

    // =========================
    // LOAD SCENE
    // =========================

    public void LoadScene(string sceneName)
    {
        if (isLoading)
            return;

        if (loadingPanel == null ||
            progressFill == null ||
            progressBar == null ||
            hedgehogIcon == null)
        {
            Debug.LogError(
                "[LoadingManager] Missing UI references!"
            );

            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                "[LoadingManager] Scene not found: " + sceneName
            );

            return;
        }

        isLoading = true;

        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        displayedProgress = 0f;
        animationTime = 0f;
        lastPercent = -1;

        loadingPanel.SetActive(true);

        Canvas.ForceUpdateCanvases();

        ShowRandomTip();
        UpdateProgress(0f);

        // Cho Loading Screen hien thi truoc
        yield return null;

        float startTime = Time.realtimeSinceStartup;

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(sceneName);

        if (operation == null)
        {
            loadingPanel.SetActive(false);
            isLoading = false;
            yield break;
        }

        operation.allowSceneActivation = false;

        while (true)
        {
            float actualProgress = Mathf.Clamp01(
                operation.progress / 0.9f
            );

            float elapsedTime =
                Time.realtimeSinceStartup - startTime;

            float timeProgress = Mathf.Clamp01(
                elapsedTime /
                Mathf.Max(0.01f, minimumLoadingTime)
            );

            float targetProgress = Mathf.Min(
                actualProgress,
                timeProgress
            );

            displayedProgress = Mathf.MoveTowards(
                displayedProgress,
                targetProgress,
                Mathf.Max(0.01f, progressSpeed) *
                Time.unscaledDeltaTime
            );

            animationTime += Time.unscaledDeltaTime;

            UpdateProgress(displayedProgress);

            if (operation.progress >= 0.9f &&
                displayedProgress >= 0.999f)
            {
                break;
            }

            yield return null;
        }

        // Loading 100%
        UpdateProgress(1f);

        yield return new WaitForSecondsRealtime(0.15f);

        // Khoi phuc TimeScale khi Restart hoac Return Home
        Time.timeScale = 1f;

        // Cho phep chuyen scene
        operation.allowSceneActivation = true;

        while (!operation.isDone)
        {
            yield return null;
        }

        loadingPanel.SetActive(false);

        isLoading = false;
    }

    // =========================
    // UPDATE PROGRESS
    // =========================

    private void UpdateProgress(float progress)
    {
        progress = Mathf.Clamp01(progress);

        progressFill.fillAmount = progress;

        int percent = Mathf.FloorToInt(progress * 100f);

        // Chi cap nhat text khi phan tram thay doi
        if (loadingText != null && percent != lastPercent)
        {
            loadingText.SetText(
                "LOADING... {0:0}%",
                percent
            );

            lastPercent = percent;
        }

        UpdateHedgehog(progress);
    }

    // =========================
    // HEDGEHOG MOVEMENT
    // =========================

    private void UpdateHedgehog(float progress)
    {
        float barWidth = progressBar.rect.width;

        float positionX = Mathf.Lerp(
            startOffset,
            barWidth - endOffset,
            progress
        );

        float bounce = 0f;
        float rotation = 0f;

        if (progress < 1f)
        {
            bounce = Mathf.Abs(
                Mathf.Sin(animationTime * bounceSpeed)
            ) * bounceHeight;

            rotation = Mathf.Sin(
                animationTime * bounceSpeed
            ) * rotationAmount;
        }

        hedgehogIcon.anchoredPosition = new Vector2(
            positionX,
            heightOffset + bounce
        );

        hedgehogIcon.localRotation = Quaternion.Euler(
            0f,
            0f,
            rotation
        );
    }

    // =========================
    // RANDOM GAME TIPS
    // =========================

    private void ShowRandomTip()
    {
        if (tipText == null ||
            tips == null ||
            tips.Length == 0)
            return;

        int index = Random.Range(0, tips.Length);

        if (tips.Length > 1)
        {
            while (index == lastTipIndex)
            {
                index = Random.Range(0, tips.Length);
            }
        }

        lastTipIndex = index;

        tipText.text = "TIP: " + tips[index];
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
