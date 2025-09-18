using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using RGVA;
using Coffee.UISoftMask;
using DG.Tweening;

public class SoftMaskSlicerUiHandler : MonoBehaviour
{
    [SerializeField, ReadOnly] private SoftMask m_SoftMask; 

    [Button]
    private void SetRef()
    {
        m_SoftMask = GetComponent<SoftMask>();
    }

    public Tweener FadeIn( float i_Seconds = 0.5f )
    {
        return DOTween.To( () => m_SoftMask.alpha, x => m_SoftMask.alpha = x, 1f, i_Seconds ).SetEase(Ease.Linear);
    }

    public Tweener FadeOut( float i_Seconds = 0.5f )
    {
        return DOTween.To( () => m_SoftMask.alpha, x => m_SoftMask.alpha = x, 0f, i_Seconds ).SetEase(Ease.Linear);
    }
}
