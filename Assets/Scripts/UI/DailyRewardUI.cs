
using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DailyRewardUI : MonoBehaviour
{
    // =========================
    // PLAYER PREFS KEYS
    // =========================

    private const string CurrentDayKey =
        "DailyRewardCurrentDay";

    private const string LastClaimDateKey =
        "DailyRewardLastClaimDate";

    // =========================
    // REFERENCES
    // =========================

    [Header("Panel References")]
    [SerializeField] private GameObject dailyRewardPanel;

    [Header("Button References")]
    [SerializeField] private Button openButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button claimButton;
    [SerializeField] private TMP_Text claimButtonText;

    [Header("Day Cards")]
    [SerializeField]
    private Image[] dayBackgrounds =
        new Image[7];

    [Header("Day Sprites")]
    [SerializeField] private Sprite normalDaySprite;
    [SerializeField] private Sprite activeDaySprite;
    [SerializeField] private Sprite claimedDaySprite;

    [Header("Notification")]
    [SerializeField] private GameObject notificationBadge;

    [Header("Runtime Information")]
    [SerializeField] private int currentDay;
    [SerializeField] private bool canClaim;

    private bool isClaiming;
    private float refreshTimer;

    // =========================
    // INITIALIZATION
    // =========================

    private void Start()
    {
        dailyRewardPanel.SetActive(false);

        if (openButton != null)
            openButton.onClick.AddListener(Open);

        if (closeButton != null)
            closeButton.onClick.AddListener(Close);

        if (claimButton != null)
            claimButton.onClick.AddListener(Claim);

        RefreshUI();
    }

    private void Update()
    {
        refreshTimer += Time.unscaledDeltaTime;

        // Kiểm tra ngày mới mỗi giây
        if (refreshTimer >= 1f)
        {
            refreshTimer = 0f;
            RefreshUI();
        }
    }

    // =========================
    // DATE
    // =========================

    private string Today
    {
        get
        {
            return DateTime.Today.ToString(
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture
            );
        }
    }

    private bool CanClaimToday()
    {
        string lastClaimDate = PlayerPrefs.GetString(
            LastClaimDateKey,
            ""
        );

        // Chưa từng nhận thưởng
        if (string.IsNullOrEmpty(lastClaimDate))
            return true;

        DateTime lastDate;

        if (DateTime.TryParseExact(
            lastClaimDate,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out lastDate))
        {
            return DateTime.Today > lastDate.Date;
        }

        return false;
    }

    // =========================
    // OPEN / CLOSE PANEL
    // =========================

    public void Open()
    {
        RefreshUI();

        dailyRewardPanel.transform.SetAsLastSibling();
        dailyRewardPanel.SetActive(true);
    }

    public void Close()
    {
        dailyRewardPanel.SetActive(false);
    }

    // =========================
    // REFRESH UI
    // =========================

    public void RefreshUI()
    {
        currentDay = Mathf.Clamp(
            PlayerPrefs.GetInt(CurrentDayKey, 1),
            1,
            8
        );

        canClaim = CanClaimToday();

        // Sau Day 7, sang ngày mới
        // sẽ bắt đầu lại từ Day 1
        if (currentDay == 8 && canClaim)
        {
            currentDay = 1;

            PlayerPrefs.SetInt(CurrentDayKey, 1);
            PlayerPrefs.Save();
        }

        // Cập nhật nút Claim
        if (claimButton != null)
        {
            claimButton.interactable =
                canClaim && !isClaiming;
        }

        // Cập nhật chữ trên nút Claim
        if (claimButtonText != null)
        {
            claimButtonText.text =
                canClaim ? "CLAIM" : "CLAIMED";
        }

        // Cập nhật dấu chấm than
        if (notificationBadge != null)
        {
            notificationBadge.SetActive(canClaim);
        }

        // Cập nhật màu nền 7 ngày
        for (int i = 0; i < 7; i++)
        {
            int dayNumber = i + 1;

            bool isClaimed =
                dayNumber < currentDay;

            bool isActive =
                dayNumber == currentDay &&
                canClaim;

            if (i >= dayBackgrounds.Length ||
                dayBackgrounds[i] == null)
            {
                continue;
            }

            Sprite targetSprite;

            if (isClaimed)
            {
                // Đã nhận: xanh lá cây
                targetSprite = claimedDaySprite;
            }
            else if (isActive)
            {
                // Có thể nhận: vàng
                targetSprite = activeDaySprite;
            }
            else
            {
                // Chưa mở khóa: xanh xám
                targetSprite = normalDaySprite;
            }

            if (targetSprite != null)
            {
                dayBackgrounds[i].sprite =
                    targetSprite;
            }
        }
    }

    // =========================
    // CLAIM REWARD
    // =========================

    public void Claim()
    {
        // Chống nhận thưởng nhiều lần
        if (isClaiming || !CanClaimToday())
            return;

        RefreshUI();

        if (currentDay < 1 || currentDay > 7)
            return;

        isClaiming = true;

        int rewardDay = currentDay;

        if (claimButton != null)
            claimButton.interactable = false;

        // Lưu ngày đã nhận
        PlayerPrefs.SetString(
            LastClaimDateKey,
            Today
        );

        // Chuyển tiến độ sang ngày tiếp theo
        PlayerPrefs.SetInt(
            CurrentDayKey,
            rewardDay + 1
        );

        // Cộng tài nguyên
        GiveReward(rewardDay);

        PlayerPrefs.Save();

        isClaiming = false;

        // Cập nhật màu nền và nút Claim
        RefreshUI();

        // Hiển thị popup YOU RECEIVED
        ShowRewardPopup(rewardDay);

        Debug.Log(
            "[DailyReward] Claimed Day " +
            rewardDay
        );
    }

    // =========================
    // GIVE REWARD
    // =========================

    private void GiveReward(int day)
    {
        switch (day)
        {
            case 1:
                PlayerData.AddCoins(2000);
                break;

            case 2:
                PlayerData.AddShield(1);
                break;

            case 3:
                PlayerData.AddDiamonds(3);
                break;

            case 4:
                PlayerData.AddCoins(5000);
                break;

            case 5:
                PlayerData.AddMagnet(1);
                break;

            case 6:
                PlayerData.AddCoins(10000);
                break;

            case 7:
                PlayerData.AddDiamonds(10);
                break;
        }
    }

    // =========================
    // SHOW REWARD POPUP
    // =========================

    private void ShowRewardPopup(int day)
    {
        if (RewardPopupUI.Instance == null)
        {
            Debug.LogWarning(
                "RewardPopupUI not found!"
            );

            return;
        }

        switch (day)
        {
            case 1:
                RewardPopupUI.Instance
                    .ShowCoins(2000);
                break;

            case 2:
                RewardPopupUI.Instance
                    .ShowShield(1);
                break;

            case 3:
                RewardPopupUI.Instance
                    .ShowDiamonds(3);
                break;

            case 4:
                RewardPopupUI.Instance
                    .ShowCoins(5000);
                break;

            case 5:
                RewardPopupUI.Instance
                    .ShowMagnet(1);
                break;

            case 6:
                RewardPopupUI.Instance
                    .ShowCoins(10000);
                break;

            case 7:
                RewardPopupUI.Instance
                    .ShowDiamonds(10);
                break;
        }
    }

    // =========================
    // CLEANUP
    // =========================

    private void OnDestroy()
    {
        if (openButton != null)
            openButton.onClick.RemoveListener(Open);

        if (closeButton != null)
            closeButton.onClick.RemoveListener(Close);

        if (claimButton != null)
            claimButton.onClick.RemoveListener(Claim);
    }

    // =========================
    // EDITOR TEST
    // =========================

#if UNITY_EDITOR

    [ContextMenu("Test Next Day")]
    private void TestNextDay()
    {
        PlayerPrefs.SetString(
            LastClaimDateKey,
            DateTime.Today.AddDays(-1).ToString(
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture
            )
        );

        PlayerPrefs.Save();

        if (Application.isPlaying)
            RefreshUI();

        Debug.Log("[DailyReward] Next Day!");
    }

    [ContextMenu("Reset Daily Reward Progress")]
    private void ResetDailyReward()
    {
        PlayerPrefs.DeleteKey(CurrentDayKey);
        PlayerPrefs.DeleteKey(LastClaimDateKey);

        PlayerPrefs.Save();

        if (Application.isPlaying)
            RefreshUI();

        Debug.Log("[DailyReward] Progress Reset!");
    }

#endif
}
