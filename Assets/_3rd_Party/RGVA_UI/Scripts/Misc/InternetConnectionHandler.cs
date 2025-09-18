using System.Collections;
using System;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace RGVA.UI
{
    public class InternetConnectionHandler : MonoBehaviour
    {
        public static InternetConnectionHandler instance;

        [SerializeField, Header("Ui References")]
        private Button buttonExit;

        [SerializeField, Space]
        private GameObject panelMain;
        [SerializeField]
        private RectTransform panelWindow;

        [SerializeField, Range(1, 360)]
        private int delayTime = 60;

        private bool isDialogEnabled = false;

        private void Awake()
        {
            if (instance == null)
                instance = this;
            else
                Destroy(gameObject);
        }

        private void Start()
        {
            panelWindow.DoScaleToCenter(Vector3.zero, 0);
            buttonExit.onClick.AddListener(HideWarningDialog);
        }

        private void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }

        private IEnumerator CheckInternetConnectionCoroutine()
        {
            for (; ; )
            {
                yield return new WaitForSeconds(delayTime);
                if(!isDialogEnabled)
                    CheckInternetConnection(isInternetAvailable =>
                    {
                         if(!isInternetAvailable)
                            ShowWarningDialaog();
                    });
                yield return null;
            }
        }

        private IEnumerator CheckConnectionCoroutine(Action<bool> isInternetAvailable)
        {
            UnityWebRequest request = new UnityWebRequest("http://google.com");
            yield return request.SendWebRequest();
            if (request.error != null)
                isInternetAvailable(false);
            else
                isInternetAvailable(true);
            yield return null;
        }

        private void HideWarningDialog()
        {
            panelWindow.DoScaleToCenter(Vector3.zero, 0.2f, () =>
            {
                instance.isDialogEnabled = false;
#if UNITY_EDITOR
                SceneManager.LoadScene(0);
#elif UNITY_ANDROID
                Application.Quit();
#endif
            });
        }

        public static void ShowWarningDialaog()
        {
            instance.isDialogEnabled = true;
            instance.panelMain.gameObject.SetActive(true);
            instance.panelWindow.DoScaleToCenter(Vector3.one, 0.2f);
        }

        public static void CheckInternetConnection(Action<bool> isInternetAvailable)
        {
            instance.StartCoroutine(instance.CheckConnectionCoroutine(isInternetAvailable));
        }

        public static void StartCheckingInternetConnection(int delayTime = 0)//Override delay time
        {
            if(delayTime > 0) instance.delayTime = delayTime;
            instance.StartCoroutine(instance.CheckInternetConnectionCoroutine());
        }
    }
}