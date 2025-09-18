using System;
using UnityEngine;
using RGVA.Firebase;
public class DetectInputEvents : MonoBehaviour
{
    public float UpdateRate = 1f;

    private float m_Counter;
    private bool m_Update;
    public static bool Stop = true;
    private void Start()
    {
        m_Counter = UpdateRate;
    }

    private void Update()
    {
        if (Stop) return;
#if UNITY_EDITOR || UNITY_WEBGL || UNITY_STANDALONE
        if (Input.anyKeyDown)
        {
            m_Update = true;
        }
#elif UNITY_ANDROID || UNITY_IOS
        if (Input.touchCount > 0)
        {
            m_Update = true;
        }
#endif
        m_Counter += Time.deltaTime;
        if (m_Counter >= UpdateRate)
        {
            if (m_Update && FirebaseManager.Instance.IsFirebaseInitialized)
            {
                m_Update = false;
                m_Counter = 0;
                FirebaseFirestoreHandler.Instance.UpdateLastActivityDate(GetTimeStamp(), "Web");
            }
        }
    }

    public static string GetTimeStamp() => DateTime.UtcNow.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");// TimeManager.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
}
