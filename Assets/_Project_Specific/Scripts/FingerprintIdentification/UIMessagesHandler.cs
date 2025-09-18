using System.Collections;
using UnityEngine;
using RGVA;
using Sirenix.OdinInspector;
using DG.Tweening;

namespace FingerprintIdentification
{
    public class UIMessagesHandler : Singleton<UIMessagesHandler>
    {
        [Header("References")]
        [SerializeField, ReadOnly] private MessageBox m_MessageBox;
        [SerializeField, ReadOnly] private CanvasGroup m_Overlay;
        [SerializeField, ReadOnly] private GameObject m_ClickBlockerOverlay;

        [Button]
        public void SetRef()
        {
            m_MessageBox = transform.FindDeepChild<MessageBox>("MessageBox - Pop-up");
            m_Overlay = transform.FindDeepChild<CanvasGroup>("UI Overlay");
            m_ClickBlockerOverlay = transform.FindDeepChild<GameObject>("UI Overlay - Click Blocker");
        }

        public void DisplayMessage(string i_Message, bool i_IsFinalMessage = false, CloseMessageBoxEvent i_Callback = null)
        {
            StartCoroutine(DisplayMessageCRTN(i_Message, i_IsFinalMessage, i_Callback));
        }

        private IEnumerator DisplayMessageCRTN(string i_message, bool i_isFinalMessage, CloseMessageBoxEvent i_Callback = null)
        {
            // m_MessageBox.show
            if (i_isFinalMessage)
            {
                // Fade in overlay
                Tweener overlayTweener = DOTween.To(() => m_Overlay.alpha, floatX => m_Overlay.alpha = floatX, 1f, 1f);
                yield return overlayTweener.WaitForCompletion();

                // Show message box
                m_MessageBox.Show(i_message, MessageBox.ActionOnClickContinue.BackToMainMenu, i_Callback);
            }
            else
            {
                // Show overlay
                m_Overlay.alpha = 1f;

                // Block clicks
                m_ClickBlockerOverlay.SetActive(true);

                // Show message box
                m_MessageBox.Show(i_message, MessageBox.ActionOnClickContinue.CloseMessageBox, i_Callback);

            }
        }

        public void DisableClickBlocker()
        {
            m_ClickBlockerOverlay.SetActive(false);
        }

        public void HideOverlay()
        {
            m_Overlay.alpha = 0f;
        }
    }
}