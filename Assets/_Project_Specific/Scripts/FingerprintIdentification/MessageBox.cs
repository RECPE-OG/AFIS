using UnityEngine;
using UnityEngine.UI;
using RGVA;
using TMPro;
using Sirenix.OdinInspector;

namespace FingerprintIdentification
{
    public delegate void CloseMessageBoxEvent();

    public class MessageBox : MonoBehaviour
    {

        public CloseMessageBoxEvent OnCloseMessageBox;

        public enum ActionOnClickContinue
        {
            CloseMessageBox,
            RestartScene,
            BackToMainMenu
        }

        [SerializeField, ReadOnly] private TextMeshProUGUI m_Text;
        [SerializeField, ReadOnly] private GameObject m_MessageBoxContainer;
        [SerializeField, ReadOnly] private TextMeshProUGUI m_ConfirmButtonText;
        [SerializeField, ReadOnly] private Button m_ConfirmButton;

        private ActionOnClickContinue m_ActionOnContinue = ActionOnClickContinue.CloseMessageBox;

        [Button]
        public void SetRef()
        {
            m_Text = transform.FindDeepChild<TextMeshProUGUI>("MessageBoxText");
            m_MessageBoxContainer = transform.FindDeepChild<GameObject>("Container and Background");
            m_ConfirmButtonText = transform.FindDeepChild<TextMeshProUGUI>("Confirm Button Text");
            m_ConfirmButton = transform.FindDeepChild<Button>("ConfirmButton");
        }

        public void Show(string i_message, ActionOnClickContinue i_action, CloseMessageBoxEvent i_Callback)
        {
            OnCloseMessageBox = i_Callback;
            m_ActionOnContinue = i_action;
            m_Text.text = i_message;
            m_MessageBoxContainer.SetActive(true);
        }

        private void OnEnable()
        {
            m_ConfirmButton.onClick.AddListener( OnButtonClick );
        }

        private void OnDisable()
        {
            m_ConfirmButton.onClick.RemoveAllListeners();
        }


        private void OnButtonClick()
        {
            switch (m_ActionOnContinue)
            {
                case ActionOnClickContinue.CloseMessageBox:
                    m_MessageBoxContainer.SetActive(false);
                    UIMessagesHandler.Instance.DisableClickBlocker();
                    UIMessagesHandler.Instance.HideOverlay();
                    break;

                case ActionOnClickContinue.RestartScene:
                    Managers.Instance.GetLoadingManager().LoadScene(eSceneNames.AFISMain);
                    break;

                case ActionOnClickContinue.BackToMainMenu:
                    Managers.Instance.GetLoadingManager().LoadScene(eSceneNames.AFISMainMenu);
                    break;

                default:
                    Managers.Instance.GetLoadingManager().LoadScene(eSceneNames.AFISMain);
                    break;
            }

            OnCloseMessageBox?.Invoke();
            OnCloseMessageBox = null;
        }

        public void OnCursorEnter()
        {
            m_ConfirmButtonText.fontStyle = FontStyles.Bold;
        }

        public void OnCursorExit()
        {
           m_ConfirmButtonText.fontStyle = FontStyles.Normal;
        }
    }
}