using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
using RGVA;
using TMPro;
using DG.Tweening;

public class QuitUiHandler : MonoBehaviour
{
    public delegate void OnOkEvent();
    public event OnOkEvent OnOk;

    [TextArea(5,2)]
    public string BackToMainMenu;
    [TextArea(5, 2)]
    public string ExitGame;

    [SerializeField, ReadOnly] private Button m_CloseButton;
    [SerializeField, ReadOnly] private Button m_OkButton;
    [SerializeField, ReadOnly] private Button m_BackButtonScreen;
    [SerializeField, ReadOnly] private TextMeshProUGUI m_Message;
    [SerializeField, ReadOnly] private Transform m_Panel;

    private bool m_IsExitGame = true;

    [Button]
    private void SetRef()
    {
        m_CloseButton = transform.FindDeepChild<Button>("CloseButton");
        m_OkButton = transform.FindDeepChild<Button>("OkButton");
        m_BackButtonScreen = transform.FindDeepChild<Button>("BackButtonScreen");
        m_Message = transform.FindDeepChild<TextMeshProUGUI>("Message");
        m_Panel = transform.FindDeepChild("Panel");
    }

    private void OnEnable()
    {
        m_CloseButton.onClick.AddListener(()=> Close());
        m_BackButtonScreen.onClick.AddListener(() => Close());
        m_OkButton.onClick.AddListener(Ok);
    }

    private void OnDisable()
    {
        m_CloseButton.onClick.RemoveListener(() => Close());
        m_BackButtonScreen.onClick.RemoveListener(() => Close());
        m_OkButton.onClick.RemoveListener(Ok);
    }

    public void Ok()
    {
        Close().OnComplete(()=> 
        {
            OnOk?.Invoke();
            gameObject.SetActive(false);
        });
    }

    [Button]
    public Tweener Close()
    {
        m_Panel.DOKill();
        return m_Panel.DOScale(0, .5f).SetEase(Ease.InBack).OnComplete(()=> gameObject.SetActive(false));
    }

    [Button]
    public Tweener Open(bool i_IsExitGame = true)
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer && i_IsExitGame)
        {
            return null;
        }
        m_IsExitGame = i_IsExitGame;
        m_Message.text = i_IsExitGame ? ExitGame : BackToMainMenu;
        gameObject.SetActive(true);
        m_Panel.DOKill();
        m_Panel.SetLocalScale(Vector3.zero);
        return m_Panel.DOScale(1, .5f).SetEase(Ease.OutBack);
    }
}
