using UnityEngine;
using UnityEngine.UI;
using RGVA;
using Sirenix.OdinInspector;

public class LoadingUiHandler : Singleton<LoadingUiHandler>
{
    [SerializeField, ReadOnly] private Image m_ImageFill;

    [Button]
    private void SetRef()
    {
        m_ImageFill = transform.FindDeepChild<Image>("LoadingBarFill");
    }

    public void Set(float i_CurrentValue, float i_MaxValue)
    {
        m_ImageFill.FillAmount(i_CurrentValue, i_MaxValue);
    }

  
}
