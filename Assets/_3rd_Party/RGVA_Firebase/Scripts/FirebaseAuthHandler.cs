using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FirebaseWebGL.Examples.Utils;
using FirebaseWebGL.Scripts.FirebaseBridge;
using FirebaseWebGL.Scripts.Objects;
using RGVA.UI;
using RGVA.Firebase.Datas;

namespace RGVA.Firebase
{
    [ExecutionOrder(eExecutionOrder.FirebaseAuth)]
    public class FirebaseAuthHandler : Singleton<FirebaseAuthHandler>
    {
        public delegate void AuthEvent(FirebaseUser i_UserData);
        public delegate void AuthEventUser(UserData i_UserData);
        public delegate void AuthFailedEvent(string i_Error);
        public static event AuthEventUser OnSignInSuccess;
        public static event AuthEvent OnSignOutSuccess;
        public static event AuthFailedEvent OnSignInFailed;

        private bool m_IsInitialized;
        private static FirebaseUser m_User;

        private void Init()
        {
            StartCoroutine(CheckFirebase());
        }

        private IEnumerator CheckFirebase()
        {
            while (!FirebaseManager.Instance.IsFirebaseInitialized)
            {
                yield return null;
            }
            m_IsInitialized = true;
            FirebaseAuth.OnAuthStateChanged(gameObject.name, nameof(SignInSuccess), nameof(SignOutSuccess));
        }

        private void SignInSuccess(string user)
        {
            m_User = StringSerializationAPI.Deserialize(typeof(FirebaseUser), user) as FirebaseUser;

            Debug.Log("success" + m_User.uid);
            FirebaseFirestoreHandler.Instance.GetUserData(m_User.uid, OnUserInfoRetrieved);
        }

        private void SignInSuccessInfo(string user)
        {
            Debug.Log("success" + user);
        }

        private void SignInFailed(string error)
        {
            Debug.Log("failed");
            var parsedError = StringSerializationAPI.Deserialize(typeof(FirebaseError), error) as FirebaseError;
            LoadingUIHandler.Hide("Email or Password is Incorrect.");
        }
        private void SignOutSuccess(string user)
        {
            Debug.Log("Signs out" + user);
            DetectInputEvents.Stop = true;
            FirebaseFirestoreHandler.Instance.UpdateLastActivityDate(null, null, false);
            OnSignOutSuccess?.Invoke(m_User);
            m_User = null;
            LoadingUIHandler.Hide("Signed Out.");
        }

        private void SignOutFailed(string error)
        {
            LoadingUIHandler.Hide("Sign Out Failed.");
        }

        private static void OnUserInfoRetrieved(UserData i_UserData)
        {
            DetectInputEvents.Stop = false;
            OnSignInSuccess?.Invoke(i_UserData);
            FirebaseFirestoreHandler.Instance.UpdateLastActivityDate(null, "Web", false);
            LoadingUIHandler.Hide("Signed In.", LoadingUIHandler.eMessageType.Success);
        }


        public static void Initialize()
        {
            if (!Instance.m_IsInitialized)
                Instance.Init();
        }

        public void SignInWithEmailAndPassword(string i_Email, string i_Password)
        {
            LoadingUIHandler.Show();
            Debug.Log("Signin");
            FirebaseAuth.SignInWithEmailAndPassword(i_Email, i_Password, Instance.name, nameof(SignInSuccessInfo), nameof(SignInFailed));
        }

        public static void SignOut()
        {
            LoadingUIHandler.Show();
            FirebaseAuth.SignOut(Instance.name, nameof(SignOutSuccess), nameof(SignOutFailed));
        }

        public static FirebaseUser GetUser() => m_User;

        public static bool IsLoggedIn() => m_User != null;
    }
}
