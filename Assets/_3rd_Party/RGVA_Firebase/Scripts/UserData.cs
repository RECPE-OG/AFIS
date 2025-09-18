using System;
using System.Collections.Generic;
using UnityEngine;

namespace RGVA.Firebase.Datas
{
    [Serializable]
    public class UserData
    {
        public string FirstName;
        public string LastName;
        public string EmailAddress;
        public string School;
        public string Year;
        public string Section;
        public string Course;
        public string LastActivityDate;
        public string ActiveSession;
        public string PhotoPath;
        public string[] ActiveCodes;


        #region UserData Constructors
        public UserData()
        {
            FirstName = "";
            LastName = "";
            EmailAddress = "";
            Year = "";
            Section = "";
            Course = "";
            LastActivityDate = "";
        }

        public UserData(UserData userData)
        {
            FirstName = userData.FirstName;
            LastName = userData.LastName;
            EmailAddress = userData.EmailAddress;
        }

        public void SetLastActivityDate(string i_LastActivityDate = "")
        {
            if(i_LastActivityDate != LastActivityDate)
                LastActivityDate = i_LastActivityDate;
            else
            {
                DateTime newDate = DateTime.Now;

                LastActivityDate = newDate.ToString("yyyy-MM-dd HH:mm:ss");
            }

        }

        public string GetCode(eCodeName i_CodeName)
        {
            string activityCode = "";
            string[] codes = ActiveCodes[(int)i_CodeName].Split(':');
            if (codes.Length > 0)
            {
                if(!string.IsNullOrEmpty(codes[0]))
                    activityCode = codes[0];
            }
            return activityCode;
        }
        private string GetValidity(eCodeName i_CodeName)
        {
            string codeValidity = "";
            string[] codes = ActiveCodes[(int)i_CodeName].Split(':');
            if (codes.Length > 0)
            {
                if (!string.IsNullOrEmpty(codes[1]))
                    codeValidity = codes[1];
            }
            return codeValidity;
        }


        public DateTime GetCodeValidity(eCodeName i_CodeName)
        {
            if (GetCode(i_CodeName) == null || GetValidity(i_CodeName) == "")
            {
                return TimeManager.UtcNow.AddDays(-1);
            }
            return DateTime.Parse(GetValidity(i_CodeName));
        }
        #endregion
    }
}