namespace RGVA.UI
{
    using UnityEngine;
    using UnityEngine.UI;
    using TMPro;

    [RequireComponent(typeof(Button))]
    public class InputFieldShowPassword : MonoBehaviour
    {
        [Header("Sprite References")]
        [SerializeField]
        private Sprite iconHidden;
        [SerializeField]
        private Sprite iconShown;

        [Header("Ui References")]
        [SerializeField]
        private TMP_InputField inputField;
        [SerializeField]
        private Image icon;

        private Button button;

        [SerializeField]
        private bool isHidden = true;

        private void Start()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(OnToggle);
            HidePassword();
        }

        private void OnToggle()
        {
            if (isHidden)
                ShowPassword();
            else
                HidePassword();
        }

        private void HidePassword()
        {
            isHidden = true;
            icon.sprite = iconShown;
            inputField.contentType = TMP_InputField.ContentType.Password;
            inputField.ForceLabelUpdate();
        }

        private void ShowPassword()
        {
            isHidden = false;
            icon.sprite = iconHidden;
            inputField.contentType = TMP_InputField.ContentType.Standard;
            inputField.ForceLabelUpdate();
        }
    }

}