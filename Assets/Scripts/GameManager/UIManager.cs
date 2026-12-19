using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject homePanel;
    [SerializeField] private GameObject levelSelectionPanel;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject boosterPanel;
    [SerializeField] private GameObject animalPanel;

    [Header("Popup Panels")]
    [SerializeField] private GameObject dailyRewardPanel;

    [Header("Animal Preview")]
    [SerializeField] private GameObject animalPreviewRoot;
    [SerializeField] private GameObject animalPreviewCamera;

    [Header("Bottom Bar")]
    [SerializeField] private BottomBarManager bottomBarManager;

    private void Start()
    {
        ShowHome();
        CloseDailyReward();
    }

    private void HideAllPanels()
    {
        homePanel.SetActive(false);
        levelSelectionPanel.SetActive(false);
        shopPanel.SetActive(false);
        boosterPanel.SetActive(false);
        animalPanel.SetActive(false);

        animalPreviewRoot.SetActive(false);
        animalPreviewCamera.SetActive(false);
    }

    public void ShowHome()
    {
        HideAllPanels();

        homePanel.SetActive(true);
        bottomBarManager.SelectHome();
    }

    public void ShowLevelSelection()
    {
        HideAllPanels();

        levelSelectionPanel.SetActive(true);
        bottomBarManager.SelectHome();
    }

    public void ShowShop()
    {
        HideAllPanels();

        shopPanel.SetActive(true);
        bottomBarManager.SelectShop();
    }

    public void ShowBoosters()
    {
        HideAllPanels();

        boosterPanel.SetActive(true);
        bottomBarManager.SelectBoosters();
    }

    public void ShowAnimals()
    {
        HideAllPanels();

        animalPanel.SetActive(true);

        animalPreviewRoot.SetActive(true);
        animalPreviewCamera.SetActive(true);

        bottomBarManager.SelectAnimals();
    }

    // DAILY REWARD POPUP

    public void ShowDailyReward()
    {
        dailyRewardPanel.SetActive(true);
    }

    public void CloseDailyReward()
    {
        dailyRewardPanel.SetActive(false);
    }
}