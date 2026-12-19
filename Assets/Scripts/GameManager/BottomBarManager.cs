using UnityEngine;
using UnityEngine.UI;

public class BottomBarManager : MonoBehaviour
{
    [Header("Tab Images")]
    [SerializeField] private Image animalsTab;
    [SerializeField] private Image boostersTab;
    [SerializeField] private Image homeTab;
    [SerializeField] private Image shopTab;
    [SerializeField] private Image eventsTab;

    [Header("Tab Sprites")]
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private Sprite selectedSprite;

    

    private void ResetTabs()
    {
        animalsTab.sprite = defaultSprite;
        boostersTab.sprite = defaultSprite;
        homeTab.sprite = defaultSprite;
        shopTab.sprite = defaultSprite;
        eventsTab.sprite = defaultSprite;
    }

    private void SelectTab(Image tab)
    {
        ResetTabs();
        tab.sprite = selectedSprite;
    }

    public void SelectAnimals()
    {
        SelectTab(animalsTab);
    }

    public void SelectBoosters()
    {
        SelectTab(boostersTab);
    }

    public void SelectHome()
    {
        SelectTab(homeTab);
    }

    public void SelectShop()
    {
        SelectTab(shopTab);
    }

    public void SelectEvents()
    {
        SelectTab(eventsTab);
    }
}