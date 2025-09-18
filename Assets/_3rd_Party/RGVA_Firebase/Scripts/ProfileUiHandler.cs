using UnityEngine;
using UnityEngine.UI;
using RGVA;
using RGVA.Firebase;
using TMPro;
using Sirenix.OdinInspector;
using DG.Tweening;
using RGVA.UI;

public class ProfileUiHandler : Singleton<ProfileUiHandler>
{
    [Header("References")]
    [SerializeField, ReadOnly] private RectTransform m_ProfileSummary;
    [SerializeField, ReadOnly] private RectTransform m_SideWindow;
    [SerializeField, ReadOnly] private Transform m_ProfileWindow;
    [Space]
    [SerializeField, ReadOnly] private TextMeshProUGUI m_FullName;
    [SerializeField, ReadOnly] private TextMeshProUGUI m_FullNameSummary;
    [SerializeField, ReadOnly] private TextMeshProUGUI m_School;
    [SerializeField, ReadOnly] private TextMeshProUGUI m_YearSection;
    [SerializeField, ReadOnly] private TextMeshProUGUI m_Course;
    [Space]
    [SerializeField, ReadOnly] private Button m_ShowProfileFull;
    [SerializeField, ReadOnly] private Button m_SignOut;
    [SerializeField, ReadOnly] private Button m_Close;
    [SerializeField, ReadOnly] private Button m_CloseFull;
    [Space]
    [SerializeField, ReadOnly] private Image m_ProfileSmall;
    [SerializeField, ReadOnly] private Image m_ProfileLarge;

    private float sideWindowWidth;
    private Texture2D m_Profile;  

    [Button]
    private void SetRef()
    {
        m_ProfileSummary = transform.FindDeepChild<RectTransform>("Profile_Summary");
        m_ProfileWindow = transform.FindDeepChild("Profile_Window");
        m_SideWindow = transform.FindDeepChild<RectTransform>("Side_Window");
        m_FullName = transform.FindDeepChild<TextMeshProUGUI>("Text_FullName");
        m_FullNameSummary = transform.FindDeepChild<TextMeshProUGUI>("Text_FullNameSummary");
        m_School = transform.FindDeepChild<TextMeshProUGUI>("Text_School");
        m_YearSection = transform.FindDeepChild<TextMeshProUGUI>("Text_YearSection");
        m_Course = transform.FindDeepChild<TextMeshProUGUI>("Text_Course", true);

        m_ShowProfileFull = transform.FindDeepChild<Button>("Profile_Summary");
        m_Close = transform.FindDeepChild<Button>("Button_Close");
        m_CloseFull = transform.FindDeepChild<Button>("Button_CloseFull");
        m_SignOut = transform.FindDeepChild<Button>("Button_SignOut");

        m_ProfileSmall = transform.FindDeepChild<Image>("Image_ProfileSummary");
        m_ProfileLarge = transform.FindDeepChild<Image>("Image_Profile");

        m_ProfileSummary.gameObject.SetActive(false);
        m_ProfileWindow.gameObject.SetActive(false);
    }

    public override void Start()
    {
        base.Start();
        sideWindowWidth = -m_SideWindow.rect.width;
    }

    private void OnEnable()
    {
        m_Close.onClick.AddListener(CloseProfileFull);
        m_CloseFull.onClick.AddListener(CloseProfileFull);
        m_ShowProfileFull.onClick.AddListener(ShowProfileFull);
        m_SignOut.onClick.AddListener(SignOut);
        FirebaseAuthHandler.OnSignInSuccess += ShowSummary;
    }

    public override void OnDisable()
    {
        base.OnDisable();
        m_Close.onClick.RemoveListener(CloseProfileFull);
        m_CloseFull.onClick.RemoveListener(CloseProfileFull);
        m_ShowProfileFull.onClick.RemoveListener(ShowProfileFull);
        m_SignOut.onClick.RemoveListener(SignOut);
        FirebaseAuthHandler.OnSignInSuccess -= ShowSummary;
    }

    private void ShowProfileFull()
    {
        m_ProfileWindow.gameObject.SetActive(true);
        m_SideWindow.SetPositionX(sideWindowWidth);
        m_SideWindow.DOMoveX(0, 0.25f).SetEase(Ease.OutQuint);
        m_CloseFull.gameObject.SetActive(false);
        m_ProfileSummary.DoScaleToTop(0, 0.25f, ()=> 
        {
            m_ProfileSummary.gameObject.SetActive(false);
            m_CloseFull.gameObject.SetActive(true);
        });
    }

    private void CloseProfileFull()
    {
        m_CloseFull.gameObject.SetActive(false);
        m_SideWindow.DOMoveX(sideWindowWidth, 0.25f).SetEase(Ease.OutQuint).OnComplete(()=> 
        {
            m_ProfileWindow.gameObject.SetActive(false);
            m_CloseFull.gameObject.SetActive(true);
        });
        m_ProfileSummary.gameObject.SetActive(true);
        m_ProfileSummary.DoScaleToTop(1,  0.25f);
    }
    private void SignOut()
    {
        m_ProfileWindow.gameObject.SetActive(false);
        m_ProfileSummary.gameObject.SetActive(false);
        FirebaseAuthHandler.SignOut();
        Managers.Instance.GetLoadingManager().LoadScene(eSceneNames.AFISMainMenu);
    }
    private void ShowSummary(RGVA.Firebase.Datas.UserData i_User)
    {
        m_FullName.text = i_User.FirstName + " " + i_User.LastName;
        m_FullNameSummary.text = m_FullName.text;
        m_YearSection.text = i_User.Year + " - " + i_User.Section;
        m_Course.text = i_User.Course;
        m_School.text = i_User.School;
        m_ProfileSummary.gameObject.SetActive(true);
        m_ProfileSummary.DoScaleToTop(1, 0.25f);

        LoadProfile(i_User.PhotoPath);
    }

    private async void LoadProfile(string i_PhotoPath)
    {
        if (i_PhotoPath != null && i_PhotoPath != "")
        {
            Texture2D profileTexture = await Tools.GetRemoteTexture(i_PhotoPath);
            if (profileTexture != null)
            {
                m_ProfileLarge.sprite = Sprite.Create(profileTexture, new Rect(0, 0, profileTexture.width, profileTexture.height), new Vector2(profileTexture.width / 2, profileTexture.height / 2)); ;
            }
        }
    }
}
