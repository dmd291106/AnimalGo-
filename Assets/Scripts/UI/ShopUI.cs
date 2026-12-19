
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopUI : MonoBehaviour
{
    [Header("Coin Pack Buttons")]
    [SerializeField] private Button coin5000Button;
    [SerializeField] private Button coin50000Button;
    [SerializeField] private Button coin100000Button;

    [Header("Coin Pack Prices")]
    [SerializeField] private int coin5000Price = 1;
    [SerializeField] private int coin50000Price = 9;
    [SerializeField] private int coin100000Price = 89;

    [Header("Diamond Pack Buttons")]
    [SerializeField] private Button diamond10Button;
    [SerializeField] private Button diamond30Button;
    [SerializeField] private Button diamond80Button;

    [Header("Booster Buttons")]
    [SerializeField] private Button shieldButton;
    [SerializeField] private Button magnetButton;

    [Header("Booster Prices")]
    [SerializeField] private int shieldPrice = 3;
    [SerializeField] private int magnetPrice = 3;

    [Header("Notification")]
    [SerializeField] private GameObject notificationPanel;
    [SerializeField] private TMP_Text notificationText;
    [SerializeField] private Button notificationOkButton;

    [Header("Testing")]
    [SerializeField] private bool enableTestPurchase = true;

    private bool isPurchasing;

    // =========================
    // INITIALIZATION
    // =========================

    private void Start()
    {
        // Coin Buttons
        if (coin5000Button != null)
            coin5000Button.onClick.AddListener(Buy5000Coins);

        if (coin50000Button != null)
            coin50000Button.onClick.AddListener(Buy50000Coins);

        if (coin100000Button != null)
            coin100000Button.onClick.AddListener(Buy100000Coins);

        // Diamond Buttons
        if (diamond10Button != null)
            diamond10Button.onClick.AddListener(Buy10Diamonds);

        if (diamond30Button != null)
            diamond30Button.onClick.AddListener(Buy30Diamonds);

        if (diamond80Button != null)
            diamond80Button.onClick.AddListener(Buy80Diamonds);

        // Booster Buttons
        if (shieldButton != null)
            shieldButton.onClick.AddListener(BuyShield);

        if (magnetButton != null)
            magnetButton.onClick.AddListener(BuyMagnet);

        // Notification OK Button
        if (notificationOkButton != null)
            notificationOkButton.onClick.AddListener(HideNotification);

        // An Notification khi bat dau
        HideNotification();
    }

    // =========================
    // CHECK PURCHASE
    // =========================

    private bool CanPurchase()
    {
        if (isPurchasing)
            return false;

        if (notificationPanel != null &&
            notificationPanel.activeSelf)
            return false;

        return true;
    }

    // =========================
    // BUY COINS
    // =========================

    public void Buy5000Coins()
    {
        BuyCoins(5000, coin5000Price);
    }

    public void Buy50000Coins()
    {
        BuyCoins(50000, coin50000Price);
    }

    public void Buy100000Coins()
    {
        BuyCoins(100000, coin100000Price);
    }

    private void BuyCoins(int amount, int price)
    {
        if (!CanPurchase())
            return;

        isPurchasing = true;

        try
        {
            // Kiem tra va tru Diamonds
            if (!PlayerData.SpendDiamonds(price))
            {
                ShowNotification("NOT ENOUGH DIAMONDS");
                return;
            }

            // Cong Coins
            PlayerData.AddCoins(amount);

            // Hien thi popup nhan thuong
            if (RewardPopupUI.Instance != null)
            {
                RewardPopupUI.Instance.ShowCoins(amount);
            }

            Debug.Log(
                "[Shop] Purchased " + amount +
                " Coins for " + price + " Diamonds"
            );
        }
        finally
        {
            isPurchasing = false;
        }
    }

    // =========================
    // BUY DIAMONDS
    // =========================

    public void Buy10Diamonds()
    {
        BuyDiamonds(10);
    }

    public void Buy30Diamonds()
    {
        BuyDiamonds(30);
    }

    public void Buy80Diamonds()
    {
        BuyDiamonds(80);
    }

    private void BuyDiamonds(int amount)
    {
        if (!CanPurchase())
            return;

        isPurchasing = true;

        try
        {
#if UNITY_EDITOR

            // Mua thu trong Unity Editor
            if (enableTestPurchase)
            {
                PlayerData.AddDiamonds(amount);

                if (RewardPopupUI.Instance != null)
                {
                    RewardPopupUI.Instance.ShowDiamonds(amount);
                }

                Debug.Log(
                    "[Shop] Test purchased " +
                    amount + " Diamonds"
                );

                return;
            }

#endif

            // Chua tich hop Unity IAP
            ShowNotification("PURCHASE UNAVAILABLE");
        }
        finally
        {
            isPurchasing = false;
        }
    }

    // =========================
    // BUY SHIELD
    // =========================

    public void BuyShield()
    {
        if (!CanPurchase())
            return;

        isPurchasing = true;

        try
        {
            // Kiem tra va tru Diamonds
            if (!PlayerData.SpendDiamonds(shieldPrice))
            {
                ShowNotification("NOT ENOUGH DIAMONDS");
                return;
            }

            // Cong Shield
            PlayerData.AddShield(1);

            // Hien thi popup
            if (RewardPopupUI.Instance != null)
            {
                RewardPopupUI.Instance.ShowShield(1);
            }

            Debug.Log("[Shop] Purchased 1 Shield");
        }
        finally
        {
            isPurchasing = false;
        }
    }

    // =========================
    // BUY MAGNET
    // =========================

    public void BuyMagnet()
    {
        if (!CanPurchase())
            return;

        isPurchasing = true;

        try
        {
            // Kiem tra va tru Diamonds
            if (!PlayerData.SpendDiamonds(magnetPrice))
            {
                ShowNotification("NOT ENOUGH DIAMONDS");
                return;
            }

            // Cong Magnet
            PlayerData.AddMagnet(1);

            // Hien thi popup
            if (RewardPopupUI.Instance != null)
            {
                RewardPopupUI.Instance.ShowMagnet(1);
            }

            Debug.Log("[Shop] Purchased 1 Magnet");
        }
        finally
        {
            isPurchasing = false;
        }
    }

    // =========================
    // SHOW NOTIFICATION
    // =========================

    public void ShowNotification(string message)
    {
        Debug.Log("[Shop] " + message);

        if (notificationPanel == null ||
            notificationText == null)
        {
            Debug.LogWarning(
                "[Shop] Notification references missing!"
            );

            return;
        }

        // Cap nhat noi dung
        notificationText.text = message;

        // Dua popup len tren cac UI khac
        notificationPanel.transform.SetAsLastSibling();

        // Hien thi popup
        notificationPanel.SetActive(true);
    }

    // =========================
    // HIDE NOTIFICATION
    // =========================

    public void HideNotification()
    {
        if (notificationPanel != null)
        {
            notificationPanel.SetActive(false);
        }
    }

    // =========================
    // CLEANUP
    // =========================

    private void OnDestroy()
    {
        if (coin5000Button != null)
            coin5000Button.onClick.RemoveListener(Buy5000Coins);

        if (coin50000Button != null)
            coin50000Button.onClick.RemoveListener(Buy50000Coins);

        if (coin100000Button != null)
            coin100000Button.onClick.RemoveListener(Buy100000Coins);

        if (diamond10Button != null)
            diamond10Button.onClick.RemoveListener(Buy10Diamonds);

        if (diamond30Button != null)
            diamond30Button.onClick.RemoveListener(Buy30Diamonds);

        if (diamond80Button != null)
            diamond80Button.onClick.RemoveListener(Buy80Diamonds);

        if (shieldButton != null)
            shieldButton.onClick.RemoveListener(BuyShield);

        if (magnetButton != null)
            magnetButton.onClick.RemoveListener(BuyMagnet);

        if (notificationOkButton != null)
            notificationOkButton.onClick.RemoveListener(HideNotification);
    }
}
