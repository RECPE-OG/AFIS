namespace RGVA.UI
{
    using System;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    [RequireComponent(typeof(Image))]
    [RequireComponent(typeof(Button))]
    public class TabButtonUiHandler : MonoBehaviour
    {
        public delegate void OnTabButtonClicked(TabButtonUiHandler clickedTabButton);
        public event OnTabButtonClicked onTabButtonClicked;

        [Header("Tab Panel Settings")]
        [SerializeField]
        private string title;
        [SerializeField]
        private RectTransform panel;

        [Header("UI Rerences")]
        [SerializeField]
        private TextMeshProUGUI textName;
        [SerializeField]
        private Image imageIcon;
        [SerializeField]
        private Image imageBackground;
        //[SerializeField]
        //private Image[] imageOthers;
        [SerializeField]
        private GameObject[] otherObjects;

        //Cache

        private Button buttonTab;
        private TextMeshProUGUI textNavbarTitle;
        private Color colorActiveFg;
        private Color colorNotActiveFg;
        private bool enableBgChangeColor;
        private Color colorActiveBg;
        private Color colorNotActiveBg;

        private void Start()
        {
            buttonTab = GetComponent<Button>();
            buttonTab.onClick.AddListener(OnTabButtonClickedEvent);
            panel.DoScaleToLeft(0);
        }

        private void OnTabButtonClickedEvent()
        {
            onTabButtonClicked?.Invoke(this);
        }

        private void SetActiveOthers(bool isActivated)
        {
            if (textNavbarTitle != null) textNavbarTitle.text = title;
            if (textName != null) textName.color = isActivated ? colorActiveFg : colorNotActiveFg;
            if (imageIcon != null) imageIcon.color = isActivated ? colorActiveFg : colorNotActiveFg;
            if (enableBgChangeColor && imageBackground != null)
            {
                imageBackground.color = isActivated ? colorActiveBg : colorNotActiveBg;
            }
            if (otherObjects != null)
                foreach (var otherObject in otherObjects)
                    otherObject.SetActive(isActivated);
        }

        private void AnimatePanel(bool isActivated, Direction direction, Action onAnimateCompleted)
        {
            switch (direction)
            {
                case Direction.Left:
                    if (isActivated)
                    {
                        panel.gameObject.SetActive(true);
                        panel.DoScaleToLeft(1, 0.1f);
                    }
                    else
                        panel.DoScaleToLeft(0, 0.1f, () =>
                        {
                            panel.gameObject.SetActive(false);
                        });
                    break;
                case Direction.Right:
                    if (isActivated)
                    {
                        panel.gameObject.SetActive(true);
                        panel.DoScaleToRight(1, 0.1f);
                    }
                    else
                        panel.DoScaleToRight(0, 0.1f, () =>
                        {
                            panel.gameObject.SetActive(false);
                        });
                    break;
            }
        }

        public void SetSettings(TextMeshProUGUI textNavbarTitle, Color colorActiveFg, Color colorNotActiveFg, bool enableBgChangeColor, Color colorActiveBg, Color colorNotActiveBg)
        {
            this.textNavbarTitle = textNavbarTitle;
            this.colorActiveFg = colorActiveFg;
            this.colorNotActiveFg = colorNotActiveFg;
            this.enableBgChangeColor = enableBgChangeColor;
            this.colorActiveBg = colorActiveBg;
            this.colorNotActiveBg = colorNotActiveBg;
        }

        public void SetActive(bool isActivated)
        {
            if (panel != null)
            {
                panel.gameObject.SetActive(isActivated);
                if (isActivated)
                {
                    panel.DoScaleToLeft(1);
                }
            }

            SetActiveOthers(isActivated);
        }

        public void SetActive(bool isActivated, Direction direction, Action onAnimateCompleted = null)
        {
            if (panel != null) AnimatePanel(isActivated, direction, onAnimateCompleted);
            SetActiveOthers(isActivated);
        }

        public enum Direction { Left, Right };
    }
}
