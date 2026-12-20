using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BoosterUpgradeUI : MonoBehaviour
{
    [Header("Shield References")]
    [SerializeField] private TMP_Text shieldLevelText;
    [SerializeField] private Image[] shieldProgressBars;
    [SerializeField] private TMP_Text shieldCurrentDuration;
    [SerializeField] private TMP_Text shieldNextDuration;
    [SerializeField] private TMP_Text shieldPriceText;
    [SerializeField] private Button shieldUpgradeButton;

    [Header("Magnet References")]
    [SerializeField] private TMP_Text magnetLevelText;
    [SerializeField] private Image[] magnetProgressBars;
    [SerializeField] private TMP_Text magnetCurrentDuration;
    [SerializeField] private TMP_Text magnetNextDuration;
    [SerializeField] private TMP_Text magnetCurrentArea;
    [SerializeField] private TMP_Text magnetNextArea;
    [SerializeField] private TMP_Text magnetPriceText;
    [SerializeField] private Button magnetUpgradeButton;

    [Header("Progress Sprites")]
    [SerializeField] private Sprite filledSprite;
    [SerializeField] private Sprite emptySprite;

    [Header("Upgrade Button Sprites")]
    [SerializeField] private Sprite upgradeButtonSprite;
    [SerializeField] private Sprite maxLevelButtonSprite;

    [Header("Shield Button States")]
    [SerializeField] private GameObject shieldUpgradeLabel;
    [SerializeField] private GameObject shieldCoinIcon;
    [SerializeField] private GameObject shieldMaxLevelText;

    [Header("Magnet Button States")]
    [SerializeField] private GameObject magnetUpgradeLabel;
    [SerializeField] private GameObject magnetCoinIcon;
    [SerializeField] private GameObject magnetMaxLevelText;

    [Header("Notification References")]
    [SerializeField] private GameObject notificationPanel;
    [SerializeField] private TMP_Text notificationText;

    private void OnEnable()
    {
        PlayerData.OnDataChanged += RefreshUI;

        shieldUpgradeButton.onClick.AddListener(UpgradeShield);
        magnetUpgradeButton.onClick.AddListener(UpgradeMagnet);

        RefreshUI();
    }

    private void OnDisable()
    {
        PlayerData.OnDataChanged -= RefreshUI;

        shieldUpgradeButton.onClick.RemoveListener(UpgradeShield);
        magnetUpgradeButton.onClick.RemoveListener(UpgradeMagnet);
    }

    // =========================
    // REFRESH UI
    // =========================

    public void RefreshUI()
    {
        RefreshShieldUI();
        RefreshMagnetUI();
    }

    // =========================
    // SHIELD UI
    // =========================

    private void RefreshShieldUI()
    {
        int level = PlayerData.ShieldLevel;

        bool isMax =
            level >= PlayerData.MaxBoosterLevel;

        shieldLevelText.text =
            "LEVEL " + level + "/" +
            PlayerData.MaxBoosterLevel;

        UpdateProgressBars(shieldProgressBars, level);

        shieldCurrentDuration.text =
            PlayerData.ShieldDuration.ToString("0.#") + "s";

        shieldNextDuration.text = isMax
            ? "MAX"
            : PlayerData.GetBoosterDuration(level + 1)
                .ToString("0.#") + "s";

        shieldPriceText.text = isMax
            ? ""
            : PlayerData.GetUpgradePrice(level).ToString();

        UpdateUpgradeButton(
            shieldUpgradeButton,
            shieldUpgradeLabel,
            shieldCoinIcon,
            shieldPriceText,
            shieldMaxLevelText,
            isMax
        );
    }

    // =========================
    // MAGNET UI
    // =========================

    private void RefreshMagnetUI()
    {
        int level = PlayerData.MagnetLevel;

        bool isMax =
            level >= PlayerData.MaxBoosterLevel;

        magnetLevelText.text =
            "LEVEL " + level + "/" +
            PlayerData.MaxBoosterLevel;

        UpdateProgressBars(magnetProgressBars, level);

        magnetCurrentDuration.text =
            PlayerData.MagnetDuration.ToString("0.#") + "s";

        magnetNextDuration.text = isMax
            ? "MAX"
            : PlayerData.GetBoosterDuration(level + 1)
                .ToString("0.#") + "s";

        magnetCurrentArea.text =
            PlayerData.MagnetArea.ToString("0.#") + "m";

        magnetNextArea.text = isMax
            ? "MAX"
            : PlayerData.GetMagnetArea(level + 1)
                .ToString("0.#") + "m";

        magnetPriceText.text = isMax
            ? ""
            : PlayerData.GetUpgradePrice(level).ToString();

        UpdateUpgradeButton(
            magnetUpgradeButton,
            magnetUpgradeLabel,
            magnetCoinIcon,
            magnetPriceText,
            magnetMaxLevelText,
            isMax
        );
    }

    // =========================
    // UPGRADE BUTTON STATE
    // =========================

    private void UpdateUpgradeButton(
        Button button,
        GameObject upgradeLabel,
        GameObject coinIcon,
        TMP_Text priceText,
        GameObject maxLevelText,
        bool isMax)
    {
        if (button == null)
            return;

        // Thay đổi sprite của nút
        Sprite targetSprite = isMax
            ? maxLevelButtonSprite
            : upgradeButtonSprite;

        if (button.image != null && targetSprite != null)
        {
            button.image.sprite = targetSprite;
        }

        // Giữ nguyên màu khi nút bị khóa
        button.transition = Selectable.Transition.ColorTint;

        ColorBlock colors = button.colors;

        colors.normalColor = Color.white;
        colors.disabledColor = Color.white;
        colors.colorMultiplier = 1f;

        button.colors = colors;

        // Hiện hoặc ẩn nội dung Upgrade
        if (upgradeLabel != null)
        {
            upgradeLabel.SetActive(!isMax);
        }

        if (coinIcon != null)
        {
            coinIcon.SetActive(!isMax);
        }

        if (priceText != null)
        {
            priceText.gameObject.SetActive(!isMax);
        }

        // Hiện chữ MAX LEVEL
        if (maxLevelText != null)
        {
            maxLevelText.SetActive(isMax);
        }

        // Khóa nút khi đạt cấp tối đa
        button.interactable = !isMax;
    }

    // =========================
    // LEVEL PROGRESS
    // =========================

    private void UpdateProgressBars(Image[] bars, int level)
    {
        if (bars == null)
            return;

        for (int i = 0; i < bars.Length; i++)
        {
            if (bars[i] == null)
                continue;

            bars[i].sprite = i < level
                ? filledSprite
                : emptySprite;
        }
    }

    // =========================
    // UPGRADE SHIELD
    // =========================

    public void UpgradeShield()
    {
        if (PlayerData.ShieldLevel >= PlayerData.MaxBoosterLevel)
            return;

        if (!PlayerData.UpgradeShield())
        {
            ShowNotification("NOT ENOUGH COINS");
            return;
        }

        // Phát SFX nâng cấp thành công
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayReward();
        }

        Debug.Log(
            "Shield upgraded: " + PlayerData.ShieldLevel
        );
    }

    // =========================
    // UPGRADE MAGNET
    // =========================

    public void UpgradeMagnet()
    {
        if (PlayerData.MagnetLevel >= PlayerData.MaxBoosterLevel)
            return;

        if (!PlayerData.UpgradeMagnet())
        {
            ShowNotification("NOT ENOUGH COINS");
            return;
        }

        // Phát SFX nâng cấp thành công
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayReward();
        }

        Debug.Log(
            "Magnet upgraded: " + PlayerData.MagnetLevel
        );
    }

    // =========================
    // NOTIFICATION
    // =========================

    private void ShowNotification(string message)
    {
        if (notificationText != null)
        {
            notificationText.text = message;
        }

        if (notificationPanel != null)
        {
            notificationPanel.transform.SetAsLastSibling();
            notificationPanel.SetActive(true);
        }
    }
}