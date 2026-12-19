
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelButton : MonoBehaviour
{
    [Header("Level Information")]
    [SerializeField] private int levelNumber = 1;

    [Header("UI References")]
    [SerializeField] private Button button;
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private GameObject lockIcon;

    [Header("Level Sprites")]
    [SerializeField] private Sprite lockedSprite;
    [SerializeField] private Sprite unlockedSprite;
    [SerializeField] private Sprite completedSprite;

    private void Awake()
    {
        button.onClick.AddListener(OnLevelClicked);
    }

    private void Start()
    {
        RefreshUI();
    }

    private void OnEnable()
    {
        if (LevelManager.Instance != null)
            RefreshUI();
    }

    public void RefreshUI()
    {
        if (LevelManager.Instance == null)
            return;

        levelText.text = levelNumber.ToString();

        bool unlocked =
            LevelManager.Instance.IsUnlocked(levelNumber);

        bool completed =
            LevelManager.Instance.IsCompleted(levelNumber);

        button.interactable = unlocked;

        if (lockIcon != null)
            lockIcon.SetActive(!unlocked);

        if (completed)
        {
            background.sprite = completedSprite;
            levelText.color = Color.white;
        }
        else if (unlocked)
        {
            background.sprite = unlockedSprite;
            levelText.color = Color.white;
        }
        else
        {
            background.sprite = lockedSprite;
            levelText.color = Color.black;
        }
    }

    private void OnLevelClicked()
    {
        if (LevelManager.Instance == null)
            return;

        if (!LevelManager.Instance.IsUnlocked(levelNumber))
            return;

        if (SelectBoosterUI.Instance != null)
        {
            SelectBoosterUI.Instance.OpenPopup(levelNumber);
        }
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(OnLevelClicked);
    }
}
