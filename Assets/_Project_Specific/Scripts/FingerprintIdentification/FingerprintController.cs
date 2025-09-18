using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RGVA;
using Sirenix.OdinInspector;

namespace FingerprintIdentification 
{
    public class FingerprintController : Singleton<FingerprintController>
    {
        public float ZoomSpeed = 300;
        public float MinZoom = 0.2f;
        public float MaxZoom = 1;

        [SerializeField, ReadOnly] private Transform m_Fingerprint;

        private Vector3 m_TouchStart;

        private void Update()
        {
            if (m_Fingerprint != null)
            {
#if UNITY_EDITOR || UNITY_WEBGL || UNITY_STANDALONE
                HandleKeyboard();
#elif UNITY_ANDROID || UNITY_IOS
            HandleMobile();
#endif
            }
        }

        private void HandleKeyboard()
        {
            Zoom(Input.GetAxis("Mouse ScrollWheel"));
        }

        private void HandleMobile()
        {
            m_TouchStart = Vector3.zero;
            Touch touchZero = Input.GetTouch(0);
            Touch touchOne = Input.GetTouch(1);

            Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
            Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

            float prevMagnitude = (touchZeroPrevPos - touchOnePrevPos).magnitude;
            float currentMagnitude = (touchZero.position - touchOne.position).magnitude;

            float difference = currentMagnitude - prevMagnitude;

            Zoom(difference * 0.01f);
        }

        public void Zoom(float increment)
        {
            //if(increment < 0)
            //    FingerprintControlUiHandler.Instance.SetButton(eInputModes.ZoomOut);
            //else if (increment > 0)
            //    FingerprintControlUiHandler.Instance.SetButton(eInputModes.ZoomIn);

            m_Fingerprint.localScale += Vector3.one * (increment * (ZoomSpeed * Time.deltaTime));
            m_Fingerprint.ClampLocalScale(MinZoom, MaxZoom);
        }

        public void SetFingerprint(Transform i_FingerPrint)
        {
            if (i_FingerPrint != null)
            {
                m_Fingerprint = i_FingerPrint;
            }

        }

        public void ClearFingerprint(Transform i_FingerPrint = null)
        {
            if (m_Fingerprint == null || i_FingerPrint == m_Fingerprint)
            {
                m_Fingerprint = null;
            }
        }
    }
}