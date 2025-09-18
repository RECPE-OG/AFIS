namespace RGVA.UI
{
    using TMPro;
    using UnityEngine;
    using RGVA.Editor.ConditionalFieldAttribute;

    public class TabControlUiHandler : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField]
        private Color colorActiveFg = new Color(.9372f, .9372f, .9372f, 1);
        [SerializeField]
        private Color colorNotActiveFg = new Color(.149f, .149f, .149f, 1);
        [SerializeField]
        private bool enableBgChangeColor = false;
        [ConditionalField("enableBgChangeColor", false)]
        [SerializeField]
        private Color colorActiveBg = new Color(.9372f, .9372f, .9372f, 1);
        [ConditionalField("enableBgChangeColor", false)]
        [SerializeField]
        private Color colorNotActiveBg = new Color(.149f, .149f, .149f, 1);

        [Header("UI References")]
        [SerializeField]
        private TextMeshProUGUI textNavbarTitle;
        [SerializeField]
        private GameObject tabNavBar;

        [Header("Script References")]
        [SerializeField]
        private TabButtonUiHandler[] tabButtonUiHandlers;

        private TabButtonUiHandler currentTab;

        private void Start()
        {
            tabButtonUiHandlers = tabNavBar.GetComponentsInChildren<TabButtonUiHandler>();
            if (tabButtonUiHandlers.Length == 0)
            {
                Debug.Log("Missing Tab Buttons", this);
                return;
            }
            foreach (var tabButtonUiHandler in tabButtonUiHandlers)
            {
                tabButtonUiHandler.SetSettings(textNavbarTitle, colorActiveFg, colorNotActiveFg, enableBgChangeColor, colorActiveBg, colorNotActiveBg);
                tabButtonUiHandler.onTabButtonClicked += OnClickeTabButtonEvent;
            }
            SetDefault();
        }

        private void SetDefault()
        {
            currentTab = tabButtonUiHandlers[0];
            DeactivateAllPanel();
            currentTab.SetActive(true);
        }

        private void OnClickeTabButtonEvent(TabButtonUiHandler clickedTabButton)
        {
            if (clickedTabButton == currentTab) return;
            if (GetTabIndex(currentTab) < GetTabIndex(clickedTabButton))
            {
                currentTab.SetActive(false, TabButtonUiHandler.Direction.Left);
                clickedTabButton.SetActive(true, TabButtonUiHandler.Direction.Right);
            }
            else
            {
                currentTab.SetActive(false, TabButtonUiHandler.Direction.Right);
                clickedTabButton.SetActive(true, TabButtonUiHandler.Direction.Left);
            }
            currentTab = clickedTabButton;
        }

        private void DeactivateAllPanel()
        {
            foreach (var tabButtonUiHandler in tabButtonUiHandlers)
            {
                if (currentTab != tabButtonUiHandler)
                {
                    tabButtonUiHandler.SetActive(false);
                }
            }
        }

        private int GetTabIndex(TabButtonUiHandler tabButtonUiHandler)
        {
            for (int i = 0; i < tabButtonUiHandlers.Length; i++)
            {
                if (tabButtonUiHandler == tabButtonUiHandlers[i])
                {
                    return i;
                }
            }
            return 0;
        }
    }

}