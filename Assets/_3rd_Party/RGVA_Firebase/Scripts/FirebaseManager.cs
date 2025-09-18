using UnityEngine;
using Sirenix.OdinInspector;
using RGVA.UI;
using FirebaseWebGL.Scripts.FirebaseBridge;

namespace RGVA.Firebase
{
    [ExecutionOrder(eExecutionOrder.FirebaseManager)]
    public class FirebaseManager : Singleton<FirebaseManager>
    {
        public delegate void FirebaseManagerEvent();
        public event FirebaseManagerEvent OnFirebaseInitialized;

        public bool IsFirebaseInitialized;

        [Header("References")]
        [SerializeField, ReadOnly] private FirebaseAuthHandler m_FirebaseAuthHandler;

        [Button]
        public void SetRef()
        {
            m_FirebaseAuthHandler = GetComponentInChildren<FirebaseAuthHandler>();
        }

        protected override void OnAwakeEvent()
        {
            base.OnAwakeEvent();
            Initialize();
        }

        public void Initialize()
        {
            LoadingUIHandler.Show();
            IsFirebaseInitialized = true;
            TimeManager.InitializeTime();
            LoadingUIHandler.Hide();
        }

        public override void OnApplicationQuit()
        {
            base.OnApplicationQuit();
            FirebaseAuthHandler.SignOut();
        }
    }
}


