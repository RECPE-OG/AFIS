using UnityEngine;
using System.Collections;
using UnityEngine.Android;
using UnityEngine.Networking;
using RGVA.UI;
using System;

namespace RGVA
{
    public class LocationServiceHandler : MonoBehaviour
    {
        public static LocationServiceHandler Instance;

        private Action<string> callbackSuccess;
        private Action callbackFailed;

        private const string API_KEY = "AIzaSyAxcutWIAIJKG4G1aC2wwhQ7b1bWv4xq08";
        private const string API_LINK = "https://maps.googleapis.com/maps/api/geocode/json?latlng={0},{1}&key={2}";

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }

        public void GetCurrentAddress(Action<string> callbackSuccess, Action callbackFailed = null)
        {
            this.callbackSuccess = callbackSuccess;
            this.callbackFailed = callbackFailed;
            
#if UNITY_EDITOR
            StartCoroutine(GetGpsLocation());
#elif UNITY_ANDROID
        StartCoroutine(RequestAndroidPermission());
#endif
        }

        IEnumerator RequestAndroidPermission()
        {
            if (!Permission.HasUserAuthorizedPermission(Permission.CoarseLocation))
            {
                Permission.RequestUserPermission(Permission.CoarseLocation);
            }

            // Wait until 
            int maxWait = 15;

            while (!Input.location.isEnabledByUser && maxWait > 0)
            {
                yield return new WaitForSeconds(1);
                maxWait--;
            }

            // First, check if user has location service enabled
            if (!Input.location.isEnabledByUser)
            {
                callbackFailed?.Invoke();
                yield break;
            }
            else
            {
                StartCoroutine(GetGpsLocation());
            }
        }

        IEnumerator GetGpsLocation()
        {
            Debug.Log("Start Detecting Location");
            // Start service before querying location
            Input.location.Start(1, 1);

#if UNITY_EDITOR
            if (Input.location.status == LocationServiceStatus.Stopped)
            {
                Debug.Log("Restarting Detecting Location");
                yield return new WaitForSeconds(1);
                StartCoroutine(GetGpsLocation());
                yield break;
            }
#endif
            int maxWait = 20;
            while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
            {
                yield return new WaitForSeconds(1);
                maxWait--;
                Debug.Log(maxWait);
            }

            // Service didn't initialize in 20 seconds
            if (maxWait < 1)
            {
                Debug.Log("Timed out");
                yield break;
            }

            switch (Input.location.status)
            {
                case LocationServiceStatus.Stopped:
                    if (Input.location.isEnabledByUser)
                    {
                        Debug.Log("Restarting Detecting Location");
                        yield return new WaitForSeconds(1);
                        StartCoroutine(GetGpsLocation());
                        yield break;
                    }
                    yield break;
                case LocationServiceStatus.Running:
                    StartCoroutine(GetAddress(Input.location.lastData.latitude.ToString(), Input.location.lastData.longitude.ToString()));
                    Input.location.Stop();
                    StopCoroutine(GetGpsLocation());
                    yield break;
                case LocationServiceStatus.Failed:
                    Debug.Log("Unable to determine device location");
                    yield break;
            }
        }

        IEnumerator GetAddress(string latitude, string longitude)
        {
            var downloadLink = string.Format(API_LINK, latitude, longitude, API_KEY);
            Debug.Log(downloadLink);
            UnityWebRequest www = UnityWebRequest.Get(downloadLink);
            yield return www.SendWebRequest();

            if (www.isNetworkError || www.isHttpError)
            {
                Debug.Log(www.error);
                LoadingUIHandler.Hide("Cannot get address", LoadingUIHandler.eMessageType.Error);
            }
            else
            {
                Debug.Log(www.downloadHandler.text);
                var testResult = JsonUtility.FromJson<AddressResult>(www.downloadHandler.text);

                string barangay = "";
                string townCity = "";
                string province = "";
                string region = "";
                string country = "";

                if (testResult.status == "OK")
                {
                    foreach (var result in testResult.results)
                    {
                        if (!string.IsNullOrEmpty(barangay) && !string.IsNullOrEmpty(townCity) && !string.IsNullOrEmpty(province) && !string.IsNullOrEmpty(region) && !string.IsNullOrEmpty(country)) break;
                        foreach (var addressComponent in result.address_components)
                        {
                            foreach (var type in addressComponent.types)
                            {
                                if (type == "administrative_area_level_5" && string.IsNullOrEmpty(barangay)) barangay = addressComponent.long_name;
                                else if ((type == "locality" || type == "administrative_area_level_3") && string.IsNullOrEmpty(townCity)) townCity = addressComponent.long_name;
                                else if (type == "administrative_area_level_2" && string.IsNullOrEmpty(province)) province = addressComponent.long_name;
                                else if (type == "administrative_area_level_1" && string.IsNullOrEmpty(region)) region = addressComponent.long_name;
                                else if (type == "country" && string.IsNullOrEmpty(country)) country = addressComponent.long_name;
                            }
                        }
                    }
                }
                else
                {
                    //Error Getting Addrress
                }

                var newAdddress = barangay + "," + townCity + "," + province + "," + region + "," + country;
                Debug.Log(newAdddress);
                callbackSuccess(newAdddress);
            }
        }


        [Serializable]
        public class AddressResult
        {
            public Result[] results;
            public string status;
        }

        [Serializable]
        public class Result
        {
            public AddressComponent[] address_components;
            public string formatted_address;
            public Geometry geometry;
            public string place_id;
            public string[] types;


            [Serializable]
            public class AddressComponent
            {
                public string long_name;
                public string short_name;
                public string[] types;
            }

            [Serializable]
            public class Geometry
            {
                public Location location;
                public string location_type;
                public Viewport viewport;
                public Bounds bounds;

                [Serializable]
                public class Location
                {
                    public double lat;
                    public double lng;
                }

                [Serializable]
                public class Viewport
                {
                    public Northeast northeast;
                    public Southwest southwest;

                    [Serializable]
                    public class Northeast
                    {
                        public double lat;
                        public double lng;
                    }

                    [Serializable]
                    public class Southwest
                    {
                        public double lat;
                        public double lng;
                    }
                }

                [Serializable]
                public class Bounds
                {
                    public Northeast2 northeast;
                    public Southwest2 southwest;

                    [Serializable]
                    public class Northeast2
                    {
                        public double lat;
                        public double lng;
                    }

                    [Serializable]
                    public class Southwest2
                    {
                        public double lat;
                        public double lng;
                    }
                }
            }
        }
    }
}