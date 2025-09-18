using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
using DG.Tweening;
using RGVA;

public class LoadingFadeUiHandler : MonoBehaviour
{
    [SerializeField, ReadOnly] private Image m_FgImage;

    [Button]
    private void SetRef()
    {
        m_FgImage = transform.FindDeepChild<Image>("FgImage");
    }
    public Tweener FadeIn()
    {
        m_FgImage.SetColorAlpha(1);
        return m_FgImage.DOFade(0, 1f).SetEase(Ease.InOutQuart);
    }

    public Tweener FadeOut()
    {
        m_FgImage.SetColorAlpha(0);
        return m_FgImage.DOFade(1, 1f).SetEase(Ease.InOutQuart);
    }
}
