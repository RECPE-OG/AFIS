using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
namespace RGVA.UI
{
    public class DropDownMenu : MonoBehaviour
    {
        public delegate void OnClicked(bool isOpen);
        public event OnClicked onClickedButton;

        [SerializeField, Header("Ui References")]
        private Button button;

        [SerializeField, Header("Panel References")]
        private RectTransform panel;

        [SerializeField, Header("Sprites References")]
        private Sprite spriteActive;
        [SerializeField]
        private Sprite spriteInActive;

        bool isAnimating;
        bool isOpen;

        // Start is called before the first frame update
        void Start()
        {
            button.onClick.AddListener(() => { OnClickedButton(); });
        }

        private void OnEnable()
        {
            isOpen = true;
            OnClickedButton(0);
        }

        private void OnDisable()
        {
            isOpen = true;
            OnClickedButton(0);
        }

        private void OnClickedButton(float speed = 0.2f)
        {
            if (isAnimating) return;
            isAnimating = true;
            if (!isOpen)
            {
                isOpen = true;
                panel.gameObject.SetActive(true);
                onClickedButton?.Invoke(isOpen);
                button.image.sprite = spriteActive;
                panel.DOScaleY(1, speed).OnComplete(() => { isAnimating = false; }); ;
            }
            else
            {
                panel.DOScaleY(0, speed).OnComplete(() =>
                {
                    isOpen = false;
                    button.image.sprite = spriteInActive;
                    panel.gameObject.SetActive(false);
                    onClickedButton?.Invoke(isOpen);
                    isAnimating = false;
                });
            }
        }
    }
}