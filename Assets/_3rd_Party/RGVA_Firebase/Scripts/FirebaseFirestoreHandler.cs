using System;
using UnityEngine;
using RGVA.Firebase.Datas;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using FirebaseWebGL.Examples.Utils;
using FirebaseWebGL.Scripts.FirebaseBridge;
using FirebaseWebGL.Scripts.Objects;

namespace RGVA.Firebase
{
    public class FirebaseFirestoreHandler : Singleton<FirebaseFirestoreHandler>
    {
        [SerializeField, ReadOnly] private UserData m_CurrentUserData = new UserData();
        // private DocumentReference docRefUserData;

        public eCodeName ProjectName;

        private Action<UserData> GetUserDataCallBackSuccessful = null;
        private Action<string> GetUserActiveCodeCallBackSuccessful = null;
        private Action UpdateUserDataSuccessful = null;
        private Action AddGradeDataSuccessful = null;
        private Action<string> CallBackFailed = null;
        private void OnEnable()
        {
            GetFirestoreInstance();
        }

        private void GetFirestoreInstance()
        {
            //if (db == null)
            //{
            //    db = FirebaseFirestore.DefaultInstance;
            //}
        }

        private void OnRetrieveUserDataSuccess(string i_Users)
        {
            m_CurrentUserData = StringSerializationAPI.Deserialize(typeof(UserData), i_Users) as UserData;
            GetUserDataCallBackSuccessful?.Invoke(m_CurrentUserData);
            Debug.Log("UserData Retrieved.");
        }

        private void OnRetrieveUserCodeSuccess(string i_Users)
        {
            var newUser = StringSerializationAPI.Deserialize(typeof(UserData), i_Users) as UserData;
            GetUserActiveCodeCallBackSuccessful?.Invoke(newUser.GetCode(ProjectName));
            Debug.Log("CodeData Retrieved.");
        }

        private void OnUserDataUpdated(string i_Info)
        {
            Debug.Log("LastActivityDate Updated");
            UpdateUserDataSuccessful?.Invoke();
        }

        private void OnAddGradeSucess(string i_Info)
        {
            AddGradeDataSuccessful?.Invoke();
            Debug.Log("Grade Added.");
        }

        private void DisplayErrorObject(string error)
        {
            var parsedError = StringSerializationAPI.Deserialize(typeof(FirebaseError), error) as FirebaseError;
            CallBackFailed?.Invoke(parsedError.message);
            Debug.Log(parsedError.message);
        }

        public void GetUserData(string i_UserID, Action<UserData> i_CallBackSuccessful = null, Action<string> i_CallBackFailed = null)
        {
            GetFirestoreInstance();
            GetUserDataCallBackSuccessful = i_CallBackSuccessful;
            CallBackFailed = i_CallBackFailed;
            FirebaseFirestore.GetDocument(FirestoreConstants.COL_USERS.ToString(), i_UserID, gameObject.name, nameof(OnRetrieveUserDataSuccess), nameof(DisplayErrorObject));
        }

        public void GetCodeData(string i_UserID, Action<string> i_CallBackSuccessful = null, Action<string> i_CallBackFailed = null)
        {
            GetFirestoreInstance();
            GetUserActiveCodeCallBackSuccessful = i_CallBackSuccessful;
            CallBackFailed = i_CallBackFailed;
            FirebaseFirestore.GetDocument(FirestoreConstants.COL_USERS.ToString(), i_UserID, gameObject.name, nameof(OnRetrieveUserCodeSuccess), nameof(DisplayErrorObject));
        }

        public void UpdateLastActivityDate(string i_LastActivityDate, string i_DeviceType, bool i_UpdateLastActivity = true, Action callBackSuccessful = null)
        {
            if (Instance.m_CurrentUserData == null || FirebaseAuthHandler.GetUser() == null || FirebaseAuthHandler.GetUser().uid == "")
                return;

            if(i_UpdateLastActivity)
                m_CurrentUserData.LastActivityDate = i_LastActivityDate;
            m_CurrentUserData.ActiveSession = i_DeviceType;
            UpdateUserDataSuccessful = callBackSuccessful;
            CallBackFailed = null;
            FirebaseFirestore.UpdateDocument(FirestoreConstants.COL_USERS.ToString(), FirebaseAuthHandler.GetUser().uid, 
                StringSerializationAPI.Serialize(typeof(UserData), m_CurrentUserData), gameObject.name, nameof(OnUserDataUpdated), nameof(DisplayErrorObject));
        }

        public void AddGrade(GradeData i_GradeData, Action callBackSuccessful = null)
        {
            AddGradeDataSuccessful = callBackSuccessful;
            CallBackFailed = null;


            FirebaseFirestore.AddDocument2(FirestoreConstants.COL_AFIS, FirestoreConstants.DOC_SIMULATION_GRADES, FirestoreConstants.COL_GRADES, 
                StringSerializationAPI.Serialize(typeof(GradeData), i_GradeData), gameObject.name, nameof(OnAddGradeSucess), nameof(DisplayErrorObject));
        }

        public static UserData GetUserData() => Instance.m_CurrentUserData;
    }

}
public enum eCodeName
{
    Afis,
    CSI,
    BCM,
    ARFirearms
}
