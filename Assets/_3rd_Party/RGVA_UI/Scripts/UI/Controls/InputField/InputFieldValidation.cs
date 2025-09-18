
namespace RGVA.UI
{
    using System.Text.RegularExpressions;
    using UnityEngine;
    using TMPro;
    using RGVA.Editor.ConditionalFieldAttribute;
    using UnityEngine.UI;

    public class InputFieldValidation : MonoBehaviour
    {
        public delegate void InputFieldEvent();
        public delegate void InputFieldNavEvent(int i_NavigationOrder);
        public event InputFieldEvent OnDeselect;
        public event InputFieldNavEvent OnSelect;
        public event InputFieldEvent OnValueChanged;

        [Header("Settings")]
        public int NavigationOrder = 0;
        [SerializeField]
        private bool isRequiredField = false;
        [ConditionalField("isRequiredField", false)]
        [SerializeField]
        private bool enableRequiredSign = true;

        [SerializeField]
        private ValidationType validationType;

        //Re-type password
        [ConditionalField("validationType", false, ValidationType.ReTypePassword)]
        [SerializeField]
        [Tooltip("Set main password reference")]
        private TMP_InputField inputFieldMainPassword;

        //Character Min Length
        [ConditionalField("validationType", false, ValidationType.Password)]
        [SerializeField]
        [Range(0, 35)]
        [Tooltip("Set 0 to disable.")]
        private int charMinLength = 6;

        //Character Max Length
        [ConditionalField("validationType", false, ValidationType.Password)]
        [SerializeField]
        [Range(0, 35)]
        [Tooltip("Set 0 to disable.")]
        private int charMaxLength = 16;

        //Enable Error Message
        [SerializeField]
        private bool enableErrorMessage = false;
        [ConditionalField("enableErrorMessage", false)]
        [SerializeField]
        [Tooltip("Set Error Message reference")]
        private TextMeshProUGUI textErrorMessage;

        [Header("Ui References")]
        [SerializeField]
        private Image textAreaBackground;
        [SerializeField]
        private GameObject requiredSign;

        private TMP_InputField inputFieldToCheck;
        private string tempValue;
        private int switch_on;

        #region "ERROR_MESSAGES"
        private const string ERROR_MESSAGE_EMAIL = "Email is not valid";
        private const string ERROR_MESSAGE_PASSWORD = "Password must contains atleast 1 letter, 1 number and minimum of {0} and maximum of {1} characters.";
        private const string ERROR_MESSAGE_PASSWORD_NOT_MATCH = "Password does not match.";
        private const string ERROR_MESSAGE_REQUIRED_FIELD = "Required field.";
        private const string ERROR_MESSAGE_PHONE_NUMBER = "Phone number is not valid. Ex: +63-9123456789";
        #endregion

        #region "REGEX"
        public const string REGEX_PHONE_NUMBER = "^[0][1-9]{10}$|^[1-9]{10}$|^[1-9]{9}";
        public const string REGEX_EMAIL =
            @"^(([\w-]+\.)+[\w-]+|([a-zA-Z]{1}|[\w-]{2,}))@"
            + @"((([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\."
            + @"([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])){1}|"
            + @"([a-zA-Z]+[\w-]+\.)+[a-zA-Z]{2,4})$";

        public const string REGEX_PASSWORD = "^(((?=.*[a-z])(?=.*[A-Z]))|((?=.*[a-z])(?=.*[0-9]))|((?=.*[A-Z])(?=.*[0-9])))";
        #endregion

        public bool isValid { get; private set; }
        public bool isInteractable { get => inputFieldToCheck.IsInteractable(); }

        public string Text { get => inputFieldToCheck.text; }

        private void Awake()
        {
            PopulateInputField();
            inputFieldToCheck.onValueChanged.AddListener(OnValueChangedEvent);
            inputFieldToCheck.onDeselect.AddListener(OnDeselected);
            inputFieldToCheck.onSelect.AddListener(OnSelected);
            if (validationType == ValidationType.ReTypePassword) inputFieldMainPassword.onSelect.AddListener(OnSelectMainPassword);
            requiredSign.SetActive(isRequiredField && enableRequiredSign);
        }

        private void PopulateInputField()
        {
            if (inputFieldToCheck == null) inputFieldToCheck = GetComponent<TMP_InputField>();
        }

        private void OnEnable()
        {
            inputFieldToCheck.text = "";
            HideErrorMessage();
            isValid = !isRequiredField;
        }

        public string SetTextValue
        {
            set
            {
                inputFieldToCheck.text = value;
                OnValueChangedEvent(inputFieldToCheck.text);
            }
        }

        public void ShowError()
        {
            OnValueChangedEvent(inputFieldToCheck.text);
            OnDeselected(inputFieldToCheck.text);
        }
        
        private void OnSelected(string value)
        {
            OnSelect?.Invoke(NavigationOrder);
        }

        private void OnDeselected(string value)
        {
            if (isRequiredField)
            {
                var isValid = inputFieldToCheck.text.Length > 0;
                if (!isValid)
                {
                    ShowErrorMessage(ERROR_MESSAGE_REQUIRED_FIELD);
                    this.isValid = false;
                }
            }
            OnDeselect?.Invoke();
        }

        private void OnValueChangedEvent(string value)
        {
            isValid = CheckValueIfValid(value);
            if (isValid)
            {
                HideErrorMessage();
            }
            else
            {
                ShowErrorMessage();
            }
            OnValueChanged?.Invoke();
        }

        private bool CheckValueIfValid(string value)
        {
            var isValid = false;
            switch (validationType)
            {
                case ValidationType.None:
                    isValid = true;
                    break;
                case ValidationType.Email:
                    isValid = Regex.Match(value, REGEX_EMAIL).Success;
                    break;
                case ValidationType.Name:
                    isValid = true;
                    break;
                case ValidationType.Password:
                    isValid = Regex.Match(value, REGEX_PASSWORD + RegexCharacterLength()).Success;
                    break;
                case ValidationType.ReTypePassword:
                    isValid = value == inputFieldMainPassword.text;
                    break;
                case ValidationType.PhoneNumber:
                    if (value.Length > 10) inputFieldToCheck.text = tempValue;
                    tempValue = inputFieldToCheck.text;
                    isValid = Regex.Match(tempValue, REGEX_PHONE_NUMBER).Success;
                    break;
            }
            return isValid;
        }

        private string RegexCharacterLength() => "(?=.{" + charMinLength + "," + charMaxLength + "})";

        private void OnSelectMainPassword(string value)
        {
            inputFieldToCheck.text = "";
            HideErrorMessage();
        }

        private void ShowErrorMessage(string errorMessage = "")
        {
            textAreaBackground.color = new Color(1, .84f, .84f);

            if (!enableErrorMessage) return;

            if (errorMessage == "")
            {
                switch (validationType)
                {
                    case ValidationType.None:
                        break;
                    case ValidationType.Email:
                        errorMessage = ERROR_MESSAGE_EMAIL;
                        break;
                    case ValidationType.Name:
                        break;
                    case ValidationType.Password:
                        errorMessage = string.Format(ERROR_MESSAGE_PASSWORD, charMinLength, charMaxLength);
                        break;
                    case ValidationType.ReTypePassword:
                        errorMessage = ERROR_MESSAGE_PASSWORD_NOT_MATCH;
                        break;
                    case ValidationType.PhoneNumber:
                        errorMessage = ERROR_MESSAGE_PHONE_NUMBER;
                        break;
                }
            }

            textErrorMessage.text = errorMessage;
            textErrorMessage.gameObject.SetActive(true);
        }

        public void Select()
        {
            inputFieldToCheck.Select();
        }

        private void HideErrorMessage()
        {
            textAreaBackground.color = Color.white;

            if (!enableErrorMessage) return;

            textErrorMessage.text = "";
            textErrorMessage.gameObject.SetActive(false);
        }

        private enum ValidationType
        {
            None, Email, Name, Password, ReTypePassword, PhoneNumber
        }
    }

}
