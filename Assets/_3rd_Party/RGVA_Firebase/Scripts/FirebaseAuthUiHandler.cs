using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RGVA.UI;
using Sirenix.OdinInspector;
using RGVA.Firebase.Datas;
using FirebaseWebGL.Scripts.Objects;

namespace RGVA.Firebase
{
    public class FirebaseAuthUiHandler : MonoBehaviour
    {
        [Header("References")]
        [SerializeField, ReadOnly] private RectTransform m_SignInParent;
        [SerializeField, ReadOnly] private RectTransform m_CodeValidationParent;
        [SerializeField, ReadOnly] private Transform m_Mask;
        [Space]
        [SerializeField, ReadOnly] private InputFieldValidation m_Email;
        [SerializeField, ReadOnly] private InputFieldValidation m_Password;
        [SerializeField, ReadOnly] private TMP_InputField m_CodeValidation;
        [Space]
        [SerializeField, ReadOnly] private Button m_SignIn;
        [SerializeField, ReadOnly] private Button m_Validate;

        private int m_SelectedField = 0;

        [Button]
        private void SetRef()
        {
            m_Mask = transform.FindDeepChild("Mask");
            m_SignInParent = transform.FindDeepChild<RectTransform>("SignIn");
            m_CodeValidationParent = transform.FindDeepChild<RectTransform>("CodeValidation");
            m_Email = transform.FindDeepChild<InputFieldValidation>("Email", true);
            m_Password = transform.FindDeepChild<InputFieldValidation>("Password", true);
            m_CodeValidation = transform.FindDeepChild<TMP_InputField>("InputField_CodeValidation");
            m_SignIn = transform.FindDeepChild<Button>("ButtonText_SignIn");
            m_Validate = transform.FindDeepChild<Button>("Button_Validate");
           
        }

        private void OnLevelWasLoaded()
        {
            if (!FirebaseAuthHandler.IsLoggedIn())
            {
                ShowSignIn();
            }
        }

        private void OnEnable()
        {
            m_SignIn.onClick.AddListener(OnSignIn);
            m_Validate.onClick.AddListener(OnValidateCode);
            m_Email.OnDeselect += ValidateAuth;
            m_Email.OnSelect += OnSelect;
            m_Password.OnDeselect += ValidateAuth;
            m_Password.OnSelect += OnSelect;
            m_Password.OnValueChanged += ValidateAuth;
            m_Email.OnValueChanged += ValidateAuth;
            FirebaseAuthHandler.Initialize();
            FirebaseAuthHandler.OnSignInSuccess += OnSignInSuccess;
            FirebaseAuthHandler.OnSignOutSuccess += OnSignOutSuccess;
        }

        private void OnSelect(int i_NavigationOrder)
        {
            m_SelectedField = i_NavigationOrder;
            
        }

        private void OnDisable()
        {
            m_SignIn.onClick.RemoveListener(OnSignIn);
            m_Validate.onClick.RemoveListener(OnValidateCode);
            FirebaseAuthHandler.OnSignInSuccess -= OnSignInSuccess;
            FirebaseAuthHandler.OnSignOutSuccess -= OnSignOutSuccess;
            m_Email.OnDeselect -= ValidateAuth;
            m_Password.OnDeselect -= ValidateAuth;
            m_Password.OnValueChanged -= ValidateAuth;
            m_Email.OnValueChanged -= ValidateAuth;
        }

        private void M_Password_OnValueChanged()
        {
            throw new System.NotImplementedException();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                if (Input.GetKeyDown(KeyCode.LeftShift))
                {
                    m_SelectedField--;
                    if (m_SelectedField < 0)
                        m_SelectedField = 2;
                }
                else
                {
                    m_SelectedField++;
                    if (m_SelectedField > 2)
                        m_SelectedField = 0;
                }
                
                SelectInputs();
            }
            
        }

        private void SelectInputs()
        {
            switch (m_SelectedField)
            {
                case 0:
                    m_Email.Select();
                    break;
                case 1:
                    m_Password.Select();
                    break;
                case 2:
                    m_SignIn.Select();
                    break;
            }
        }

        private void ValidateAuth()
        {
            m_SignIn.interactable = m_Email.isValid && m_Password.isValid; 
        }

        private void OnSignIn() 
        {
            FirebaseAuthHandler.Instance.SignInWithEmailAndPassword(m_Email.Text, m_Password.Text);
        }
        private void OnValidateCode()
        {
            LoadingUIHandler.Show();
            FirebaseFirestoreHandler.Instance.GetCodeData(FirebaseAuthHandler.GetUser().uid, OnGetCodeSuccess);
        }

        private void OnGetCodeSuccess(string i_Code)
        {
            if (m_CodeValidation.text == i_Code && i_Code != "")
            {
                if (TimeManager.UtcNow.Date <= FirebaseFirestoreHandler.GetUserData().GetCodeValidity(FirebaseFirestoreHandler.Instance.ProjectName).Date)
                {
                    LoadingUIHandler.Hide("Valid Code.");
                    m_CodeValidationParent.DoScaleToCenter(Vector3.zero, 0.5f, () =>
                    {
                        m_CodeValidationParent.gameObject.SetActive(false);
                        m_Mask.gameObject.SetActive(false);
                    });
                }
                else
                {
                    LoadingUIHandler.Hide("Code Expired");
                }
            }
            else
            {
                LoadingUIHandler.Hide("Error Code.");
            }
        }
        private void OnSignInSuccess(UserData i_UserData)
        {
            m_Mask.gameObject.SetActive(true);
            m_SignInParent.DoScaleToCenter(Vector3.zero, 0.5f, () =>
            {
                m_SignInParent.gameObject.SetActive(false);
                m_CodeValidationParent.DoScaleToCenter(Vector3.zero);
                m_CodeValidationParent.gameObject.SetActive(true);
                m_CodeValidationParent.DoScaleToCenter(Vector3.one, 0.5f);
            });
        }

        private void OnSignOutSuccess(FirebaseUser i_User)
        {
            m_Mask.gameObject.SetActive(true);
            //m_SignInParent.gameObject.SetActive(true);
            //m_SignInParent.DoScaleToCenter(Vector3.zero);
            //m_SignInParent.DoScaleToCenter(Vector3.one, 0.5f);
            //m_Password.SetTextValue = "";
            //m_CodeValidationParent.gameObject.SetActive(false);
        }


        public void ShowSignIn()
        {
            m_Mask.gameObject.SetActive(true);
            m_SignInParent.gameObject.SetActive(true);
            m_SignInParent.DoScaleToCenter(Vector3.zero);
            m_SignInParent.DoScaleToCenter(Vector3.one, 0.5f);
            ValidateAuth();
        }
    }
}