using UnityEngine;
using TMPro;
using System.Collections;
using System;
using DG.Tweening;
using Sirenix.OdinInspector;

namespace RGVA.UI
{
    public class LoadingUIHandler : Singleton<LoadingUIHandler>
    {

        [Header("Message Text Colors")]
        [SerializeField]
        private Color colorNormal;
        [SerializeField]
        private Color colorError;
        [SerializeField]
        private Color colorSuccess;

        [Header("UI References")]
        [SerializeField, ReadOnly]  private RectTransform m_Logo;
        [SerializeField, ReadOnly] private RectTransform m_Rotator;
        [SerializeField, ReadOnly] private TextMeshProUGUI m_TextMessage;
        [SerializeField, ReadOnly] private GameObject canvasLoading;
        [SerializeField, ReadOnly] private GameObject canvasMask;

        private const string defaultMessage = "Loading";

        public bool isLoading { private set; get; }
        private bool isShowing = false; 
        private bool isHiding = false;

        Coroutine loadingAnimationCoroutine;
        Action onHideCompleted;
        Action onShowCompleted;
        
        [Button]
        private void SetRef()
        {
            m_Logo = transform.FindDeepChild<RectTransform>("Logo");
            m_Rotator = transform.FindDeepChild<RectTransform>("Rotator");
            m_TextMessage = transform.FindDeepChild<TextMeshProUGUI>("TextLarge");
            canvasLoading = transform.FindDeepChild<GameObject>("Canvas_Loading");
            canvasMask = transform.FindDeepChild<GameObject>("Canvas_BlockInteractable");
        }

        protected override void OnAwakeEvent()
        {
            base.OnAwakeEvent();
            m_Logo.DoScaleToCenter(Vector3.zero, 0);
            m_TextMessage.rectTransform.DoScaleToRight(1, 0);
        }

        IEnumerator LoadingAnimationCoroutine()
        {
            for (;;)
            {
                m_TextMessage.text = defaultMessage;
                yield return new WaitForSeconds(.5f);
                for (int i = 0; i < 3; i++)
                {
                    m_TextMessage.text += ".";
                    yield return new WaitForSeconds(.5f);
                }
            }
        }

        IEnumerator DelayHideCoroutine(float delayedFor = 0)
        {
            if (delayedFor > 0)
                yield return new WaitForSeconds(delayedFor);
            m_Logo.DoScaleToCenter(Vector3.zero, 0.5f, () =>
            {
                m_Rotator.DOKill();
                m_TextMessage.rectTransform.DoScaleToRight(0, 0.2f, ()=> 
                {
  
                    m_Logo.DOKill();
                    isLoading = false;
                    isHiding = false;
                    onHideCompleted?.Invoke();
                    onHideCompleted = null;
                    canvasLoading.SetActive(false);
                });
            });
        }

        private void StartLoadingAnimation()
        {
            if (loadingAnimationCoroutine == null)
                loadingAnimationCoroutine = StartCoroutine(LoadingAnimationCoroutine());
        }

        private void StopLoadingAnimation()
        {
            if (loadingAnimationCoroutine != null) StopCoroutine(loadingAnimationCoroutine);
            loadingAnimationCoroutine = null;
        }

        private void ShowLogoAndTextMessage()
        {
            isShowing = true;
            m_Logo.localScale = Vector3.zero;
            m_TextMessage.text = defaultMessage;
            m_TextMessage.rectTransform.DoScaleToRight(1, 0.2f, () => 
            {
                m_Logo.DoScaleToCenter(Vector3.one, .2f, () =>
                {
                    StartLoadingAnimation();
                    isShowing = false;
                    onShowCompleted?.Invoke();
                    onShowCompleted = null;
                    m_Rotator.DOKill();
                    m_Rotator.DORotate(new Vector3(0, 0, 12), .3f, RotateMode.Fast).SetLoops(-1, LoopType.Incremental);
                });
            });
        }

        private void ApplyColor(eMessageType messageType)
        {
            switch (messageType)
            {
                case eMessageType.Normal:
                    m_TextMessage.color = colorNormal;
                    break;
                case eMessageType.Error:
                    m_TextMessage.color = colorError;
                    break;
                case eMessageType.Success:
                    m_TextMessage.color = colorSuccess;
                    break;
            }
        }

        private void ShowUI()
        {
            if (isLoading || isShowing) return;
            if (canvasLoading.activeSelf) return;
            isLoading = true;
            canvasLoading.SetActive(true);
            ApplyColor(eMessageType.Normal);
            ShowLogoAndTextMessage();
        }

        private void HideUI(string message = "", eMessageType messageType = eMessageType.Normal)
        {
            if (isHiding) return;

            if (isShowing)
            {
                onShowCompleted = () => HideUI(message, messageType);
                return;
            }

            if (message == "")
                StartCoroutine(DelayHideCoroutine());
            else
            {
                StopLoadingAnimation();
                isHiding = true;
                m_TextMessage.rectTransform.DoScaleToRight(0, 0.2f, () =>
                {
                    m_TextMessage.text = message;
                    ApplyColor(messageType);
                    m_TextMessage.rectTransform.DoScaleToRight(1, 0.2f);
                    StartCoroutine(DelayHideCoroutine(3f));
                });  
            }
        }

        public void OnHideCompleted(Action i_Callback)
        {
            onHideCompleted = i_Callback;
        }

        public static void Show()
        {
            Instance.ShowUI();
        }

        public static LoadingUIHandler Hide()
        {
            Instance.HideUI();
            return Instance;
        }

        public static LoadingUIHandler Hide(string i_Message, eMessageType i_MessageType = eMessageType.Normal)
        {
            Instance.HideUI(i_Message, i_MessageType);
            return Instance;
        }

        private static bool isOverrided;

        public static void ShowRaycastBlocker(bool overrideAll = false)
        {
            if (Instance.isLoading && !overrideAll) return;
            Instance.isLoading = true;
            Instance.canvasMask.SetActive(true);
            isOverrided = overrideAll;
        }

        public static void HideRaycastBlocker(bool overrideAll = false)
        {
            if (isOverrided && !overrideAll) return;
            Instance.isLoading = false;
            Instance.canvasMask.SetActive(false);
            isOverrided = false;
        }

        public enum eMessageType
        {
            Normal, Error, Success
        }
    }
}