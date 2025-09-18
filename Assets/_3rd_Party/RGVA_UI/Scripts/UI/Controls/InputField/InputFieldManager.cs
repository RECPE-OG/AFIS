namespace RGVA.UI
{
    using UnityEngine;
    using TMPro;

    public class InputFieldManager : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField]
        private InputFieldValidation[] inputFieldValidations;

        private void OnEnable()
        {
            GetAllFields();
        }

        public void GetAllFields()
        {
            inputFieldValidations = GetComponentsInChildren<InputFieldValidation>();
            SetNextField();
        }

        public bool IsAllInputFieldValid()
        {
            foreach (var inputFieldValidation in inputFieldValidations)
            {
                if (!inputFieldValidation.isValid)
                {
                    Debug.Log(inputFieldValidation.isValid + " " + inputFieldValidation.name);
                    inputFieldValidation.ShowError();
                    return false;
                }
            }
            return true;
        }

        private void SetNextField()
        {
            for (int i = 0; i < inputFieldValidations.Length - 1; i++)
            {
                var inputField = inputFieldValidations[i + 1].GetComponent<TMP_InputField>();

                if (i + 2 < inputFieldValidations.Length)
                    if (i + 2 != inputFieldValidations.Length - 1 && !inputFieldValidations[i + 1].isInteractable)
                        inputField = inputFieldValidations[i + 2].GetComponent<TMP_InputField>();

                inputFieldValidations[i].GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate { OnEndEdit(inputField);  });
            }
        }

        private void OnEndEdit(TMP_InputField inputField)
        {
            if (!inputField.IsInteractable())
            {
                Debug.Log("Not Interactable");
                for (int i = 0; i < inputFieldValidations.Length - 1; i++)
                {
                    if (inputFieldValidations[i].GetComponent<TMP_InputField>() == inputField && i + 1 != inputFieldValidations.Length)
                    {

                        inputField = inputFieldValidations[i + 1].GetComponent<TMP_InputField>();
                        inputField.Select();
                        inputField.ActivateInputField();
                    }
                }
                return;
            }
            inputField.Select();
            inputField.ActivateInputField();
        }
    }
}

