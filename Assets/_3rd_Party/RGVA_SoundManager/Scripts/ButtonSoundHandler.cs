using UnityEngine;
using RGVA.Sound;
using UnityEngine.UI;
using Sirenix.OdinInspector;

[RequireComponent(typeof(Button))]
public class ButtonSoundHandler : MonoBehaviour
{
    [SerializeField, ReadOnly] private Button m_Button;
    [Button]
    private void SetRef()
    {
        m_Button = GetComponent<Button>();
    }

    private void Awake()
    {
        m_Button.onClick.AddListener(OnClicked);
    }

    private void OnClicked()
    {
        SoundManager.Instance.PlayButtonFx();
    }
}
