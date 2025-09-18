using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RGVA.UI
{ 
    public class NativeBackHandler : MonoBehaviour
    {
        public static NativeBackHandler instance;

        [SerializeField, Header("Ui References")]
        private Button buttonYes;
        [SerializeField]
        private Button buttonNo;
        [SerializeField]
        private Button buttonClose;

        [SerializeField, Space]
        private GameObject panelMain;
        [SerializeField]
        private RectTransform panelWindow;

        private Action onBackClicked;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                StartCoroutine(OnUpdate());
            }
        }

        private void Start()
        {
            buttonYes.onClick.AddListener(OnClickDialogYes);
            buttonNo.onClick.AddListener(OnClickDialogNo);
            buttonClose.onClick.AddListener(OnClickDialogNo);
            panelWindow.DoScaleToCenter(Vector3.zero, 0);
        }

        IEnumerator OnUpdate()
        {
            for (; ; )
            {
                if (Input.GetKeyDown(KeyCode.Escape) && !LoadingUIHandler.Instance.isLoading)
                    if (onBackClicked != null)
                        onBackClicked?.Invoke();
                    else
                        ShowExitDialaog();
                yield return null;
            }
        }

        private void OnClickDialogYes()
        {
            panelWindow.DoScaleToCenter(Vector3.zero, 0.2f, () =>
            {
#if UNITY_EDITOR
                SceneManager.LoadScene(0);
#elif UNITY_ANDROID
                Application.Quit();
#endif
            });
        }

        private void OnClickDialogNo()
        {
            HideExitDialog();
        }

        private void ShowExitDialaog()
        {
            panelMain.gameObject.SetActive(true);
            panelWindow.DoScaleToCenter(Vector3.one, 0.2f);
        }

        private void HideExitDialog()
        {
            panelWindow.DoScaleToCenter(Vector3.zero, 0.2f, () =>
            {
                panelMain.gameObject.SetActive(false);
            });
        }


        #region Static Methods

        public static Action GetRegisteredAction { get => instance.onBackClicked; }

        public static void OnBackClicked(Action action) => instance.onBackClicked = action;

        public static void ClearRegisteredAction()
        {
            instance.onBackClicked = null;

        }

        #endregion
    }
}
