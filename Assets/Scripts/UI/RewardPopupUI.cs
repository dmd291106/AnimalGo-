using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RewardPopupUI : MonoBehaviour
{
    public static RewardPopupUI Instance { get; private set; }

    [Header("Panel References")]
    [SerializeField] private GameObject rewardPopup;

    [Header("UI References")]
    [SerializeField] private Image rewardIcon;
    [SerializeField] private TMP_Text amountText;
    [SerializeField] private Button okButton;

    [Header("Reward Sprites")]
    [SerializeField] private Sprite coinSprite;
    [SerializeField] private Sprite diamondSprite;
    [SerializeField] private Sprite shieldSprite;
    [SerializeField] private Sprite magnetSprite;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        rewardPopup.SetActive(false);

        okButton.onClick.AddListener(Close);
    }

    // =========================
    // SHOW REWARD
    // =========================

    public void Show(Sprite icon, int amount)
    {
        if (icon == null || amount <= 0)
            return;

        rewardIcon.sprite = icon;
        rewardIcon.preserveAspect = true;

        amountText.text = amount.ToString();

        // Đưa popup lên trên các UI khác
        rewardPopup.transform.SetAsLastSibling();

        rewardPopup.SetActive(true);

        // Phát âm thanh nhận thưởng
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayReward();
        }
    }

    // =========================
    // COINS
    // =========================

    public void ShowCoins(int amount)
    {
        Show(coinSprite, amount);
    }

    // =========================
    // DIAMONDS
    // =========================

    public void ShowDiamonds(int amount)
    {
        Show(diamondSprite, amount);
    }

    // =========================
    // SHIELD
    // =========================

    public void ShowShield(int amount)
    {
        Show(shieldSprite, amount);
    }

    // =========================
    // MAGNET
    // =========================

    public void ShowMagnet(int amount)
    {
        Show(magnetSprite, amount);
    }

    // =========================
    // CLOSE POPUP
    // =========================

    public void Close()
    {
        rewardPopup.SetActive(false);
    }

    private void OnDestroy()
    {
        if (okButton != null)
        {
            okButton.onClick.RemoveListener(Close);
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }

    // =========================
    // TEST REWARDS
    // =========================

#if UNITY_EDITOR

    [ContextMenu("Test Coins")]
    private void TestCoins()
    {
        if (Application.isPlaying)
            ShowCoins(2000);
    }

    [ContextMenu("Test Diamonds")]
    private void TestDiamonds()
    {
        if (Application.isPlaying)
            ShowDiamonds(10);
    }

    [ContextMenu("Test Shield")]
    private void TestShield()
    {
        if (Application.isPlaying)
            ShowShield(1);
    }

    [ContextMenu("Test Magnet")]
    private void TestMagnet()
    {
        if (Application.isPlaying)
            ShowMagnet(1);
    }

#endif
}