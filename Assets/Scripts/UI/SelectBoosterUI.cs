using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SelectBoosterUI : MonoBehaviour
{
    public static SelectBoosterUI Instance { get; private set; }

    [Header("Popup")]
    [SerializeField] private GameObject selectBoosterPanel;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button startButton;

    [Header("Level Information")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private LevelData[] levels;

    [Header("Shield")]
    [SerializeField] private Button shieldButton;
    [SerializeField] private TMP_Text shieldCountText;
    [SerializeField] private GameObject shieldCheckIcon;
    [SerializeField] private GameObject shieldSelectedRing;

    [Header("Magnet")]
    [SerializeField] private Button magnetButton;
    [SerializeField] private TMP_Text magnetCountText;
    [SerializeField] private GameObject magnetCheckIcon;
    [SerializeField] private GameObject magnetSelectedRing;

    [Header("Runtime")]
    [SerializeField] private int selectedLevel;
    [SerializeField] private bool shieldSelected;
    [SerializeField] private bool magnetSelected;

    private bool isStarting;

    private bool IsEndlessSelected =>
        selectedLevel == LevelManager.EndlessLevel;

    private void Awake()
    {
        Instance = this;

        closeButton.onClick.AddListener(ClosePopup);
        startButton.onClick.AddListener(StartLevel);

        shieldButton.onClick.AddListener(ToggleShield);
        magnetButton.onClick.AddListener(ToggleMagnet);

        selectBoosterPanel.SetActive(false);
    }

    private void OnEnable()
    {
        PlayerData.OnDataChanged += RefreshUI;
    }

    private void OnDisable()
    {
        PlayerData.OnDataChanged -= RefreshUI;
    }

    // =========================
    // OPEN CURRENT LEVEL
    // =========================

    public void OpenCurrentLevel()
    {
        if (LevelManager.Instance == null)
            return;

        OpenPopup(LevelManager.Instance.CurrentLevel);
    }

    // =========================
    // OPEN ENDLESS MODE
    // =========================

    public void OpenEndlessMode()
    {
        OpenPopup(LevelManager.EndlessLevel);
    }

    // =========================
    // OPEN POPUP
    // =========================

    public void OpenPopup(int level)
    {
        if (LevelManager.Instance == null)
            return;

        if (!LevelManager.Instance.IsUnlocked(level))
            return;

        selectedLevel = level;

        shieldSelected = false;
        magnetSelected = false;
        isStarting = false;

        startButton.interactable = true;

        BoosterSelection.Reset();

        UpdateLevelInformation();

        selectBoosterPanel.transform.SetAsLastSibling();
        selectBoosterPanel.SetActive(true);

        RefreshUI();
    }

    // =========================
    // LEVEL INFORMATION
    // =========================

    private void UpdateLevelInformation()
    {
        // Endless Mode
        if (IsEndlessSelected)
        {
            levelText.text = "ENDLESS MODE";
            objectiveText.text = "RUN AS FAR AS YOU CAN!";

            return;
        }

        // Level thông thường
        levelText.text = "LEVEL " + selectedLevel;

        objectiveText.text = "OBJECTIVE NOT FOUND";

        foreach (LevelData data in levels)
        {
            if (data != null &&
                data.levelNumber == selectedLevel)
            {
                objectiveText.text =
                    data.objectiveDescription.ToUpperInvariant();

                return;
            }
        }

        Debug.LogWarning(
            "[SelectBooster] Missing LevelData: " +
            selectedLevel);
    }

    // =========================
    // TOGGLE SHIELD
    // =========================

    private void ToggleShield()
    {
        if (PlayerData.ShieldCount <= 0)
            return;

        shieldSelected = !shieldSelected;

        RefreshUI();
    }

    // =========================
    // TOGGLE MAGNET
    // =========================

    private void ToggleMagnet()
    {
        if (PlayerData.MagnetCount <= 0)
            return;

        magnetSelected = !magnetSelected;

        RefreshUI();
    }

    // =========================
    // REFRESH UI
    // =========================

    private void RefreshUI()
    {
        int shieldCount = PlayerData.ShieldCount;
        int magnetCount = PlayerData.MagnetCount;

        shieldCountText.text = shieldCount.ToString();
        magnetCountText.text = magnetCount.ToString();

        if (shieldCount <= 0)
            shieldSelected = false;

        if (magnetCount <= 0)
            magnetSelected = false;

        shieldButton.interactable = shieldCount > 0;
        magnetButton.interactable = magnetCount > 0;

        shieldCheckIcon.SetActive(shieldSelected);
        magnetCheckIcon.SetActive(magnetSelected);

        if (shieldSelectedRing != null)
            shieldSelectedRing.SetActive(shieldSelected);

        if (magnetSelectedRing != null)
            magnetSelectedRing.SetActive(magnetSelected);
    }

    // =========================
    // CLOSE POPUP
    // =========================

    public void ClosePopup()
    {
        if (isStarting)
            return;

        shieldSelected = false;
        magnetSelected = false;

        BoosterSelection.Reset();

        selectBoosterPanel.SetActive(false);
    }

    // =========================
    // START GAME
    // =========================

    public void StartLevel()
    {
        if (isStarting)
            return;

        if (LevelManager.Instance == null)
            return;

        if (!LevelManager.Instance.IsUnlocked(selectedLevel))
            return;

        isStarting = true;
        startButton.interactable = false;

        RefreshUI();

        BoosterSelection.SetSelection(
            shieldSelected,
            magnetSelected
        );

        string modeName = IsEndlessSelected
            ? "ENDLESS MODE"
            : "LEVEL " + selectedLevel;

        Debug.Log(
            "[SelectBooster] Mode: " + modeName +
            " | Shield: " + shieldSelected +
            " | Magnet: " + magnetSelected
        );

        LevelManager.Instance.LoadLevel(selectedLevel);
    }

    private void OnDestroy()
    {
        closeButton.onClick.RemoveListener(ClosePopup);
        startButton.onClick.RemoveListener(StartLevel);

        shieldButton.onClick.RemoveListener(ToggleShield);
        magnetButton.onClick.RemoveListener(ToggleMagnet);

        if (Instance == this)
            Instance = null;
    }
}