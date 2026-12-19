
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TopBarUI : MonoBehaviour
{
    [Header("Text References")]
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private TMP_Text diamondText;

    [Header("Button References")]
    [SerializeField] private Button coinPlusButton;
    [SerializeField] private Button diamondPlusButton;

    [Header("Manager References")]
    [SerializeField] private UIManager uiManager;

    private void OnEnable()
    {
        // Dang ky cap nhat tai nguyen
        PlayerData.OnDataChanged += RefreshUI;

        // Dang ky nut cong Coins
        if (coinPlusButton != null)
        {
            coinPlusButton.onClick.AddListener(OpenShop);
        }

        // Dang ky nut cong Diamonds
        if (diamondPlusButton != null)
        {
            diamondPlusButton.onClick.AddListener(OpenShop);
        }

        RefreshUI();
    }

    private void OnDisable()
    {
        PlayerData.OnDataChanged -= RefreshUI;

        if (coinPlusButton != null)
        {
            coinPlusButton.onClick.RemoveListener(OpenShop);
        }

        if (diamondPlusButton != null)
        {
            diamondPlusButton.onClick.RemoveListener(OpenShop);
        }
    }

    // =========================
    // UPDATE RESOURCES
    // =========================

    public void RefreshUI()
    {
        if (coinText != null)
        {
            coinText.text =
                PlayerData.TotalCoins.ToString();
        }

        if (diamondText != null)
        {
            diamondText.text =
                PlayerData.TotalDiamonds.ToString();
        }
    }

    // =========================
    // OPEN SHOP
    // =========================

    public void OpenShop()
    {
        if (uiManager == null)
        {
            Debug.LogWarning(
                "[TopBarUI] UIManager not assigned!"
            );

            return;
        }

        uiManager.ShowShop();
    }
}
