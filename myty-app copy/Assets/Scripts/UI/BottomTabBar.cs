using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BottomTabBar : MonoBehaviour
{
    [Header("Tab Buttons")]
    [SerializeField] private Button mapButton;
    [SerializeField] private Button findButton;
    [SerializeField] private Button compendiumButton;

    [Header("Tab Icons")]
    [SerializeField] private Image mapIcon;
    [SerializeField] private Image findIcon;
    [SerializeField] private Image compendiumIcon;

    [Header("Screen Containers")]
    [SerializeField] private GameObject mapScreen;
    [SerializeField] private GameObject findScreen;
    [SerializeField] private GameObject compendiumScreen;

    [Header("Colors")]
    [SerializeField] private Color activeColor = new Color(0.2f, 0.6f, 1f);
    [SerializeField] private Color inactiveColor = new Color(0.5f, 0.5f, 0.5f);

    public enum Tab { Map, Find, Compendium }
    public Tab CurrentTab { get; private set; } = Tab.Map;

    public event Action<Tab> OnTabChanged;

    private void Start()
    {
        if (mapButton != null) mapButton.onClick.AddListener(() => SelectTab(Tab.Map));
        if (findButton != null) findButton.onClick.AddListener(() => SelectTab(Tab.Find));
        if (compendiumButton != null) compendiumButton.onClick.AddListener(() => SelectTab(Tab.Compendium));

        UpdateTabVisuals();
        UpdateScreenVisibility();
    }

    private void OnDestroy()
    {
        if (mapButton != null) mapButton.onClick.RemoveAllListeners();
        if (findButton != null) findButton.onClick.RemoveAllListeners();
        if (compendiumButton != null) compendiumButton.onClick.RemoveAllListeners();
    }

    public void SelectTab(Tab tab)
    {
        if (CurrentTab == tab) return;

        CurrentTab = tab;
        UpdateTabVisuals();
        UpdateScreenVisibility();
        OnTabChanged?.Invoke(tab);

        Debug.Log($"Tab selected: {tab}");
    }

    private void UpdateTabVisuals()
    {
        // Map tab
        SetTabActive(mapIcon, CurrentTab == Tab.Map);

        // Find tab
        SetTabActive(findIcon, CurrentTab == Tab.Find);

        // Compendium tab
        SetTabActive(compendiumIcon, CurrentTab == Tab.Compendium);
    }

    private void SetTabActive(Image icon, bool isActive)
    {
        Color color = isActive ? activeColor : inactiveColor;

        if (icon != null) icon.color = color;
    }

    private void UpdateScreenVisibility()
    {
        Debug.Log($"[BottomTabBar] UpdateScreenVisibility - mapScreen:{mapScreen != null}, findScreen:{findScreen != null}, compendiumScreen:{compendiumScreen != null}");

        if (mapScreen != null) mapScreen.SetActive(CurrentTab == Tab.Map);
        if (findScreen != null)
        {
            bool shouldBeActive = CurrentTab == Tab.Find;
            Debug.Log($"[BottomTabBar] findScreen - wasActive:{findScreen.activeSelf}, settingTo:{shouldBeActive}, hasComponent:{findScreen.GetComponent<FindScreen>() != null}");
            findScreen.SetActive(shouldBeActive);
        }
        if (compendiumScreen != null) compendiumScreen.SetActive(CurrentTab == Tab.Compendium);
    }
}
