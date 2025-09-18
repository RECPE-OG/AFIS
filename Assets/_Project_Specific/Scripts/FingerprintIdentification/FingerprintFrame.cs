using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RGVA;
using Sirenix.OdinInspector;

public class FingerprintFrame : MonoBehaviour
{
    public Transform TopLeftLimit => m_TopLeftLimit;
    public Transform BottomRightLimit => m_BottomRightLimit;

    [Header("References")]
    [SerializeField] private Transform m_TopLeftLimit;
    [SerializeField] private Transform m_BottomRightLimit;

    [Button]
    private void SetRef()
    {
        m_TopLeftLimit = transform.FindDeepChild( "TopLeftTransform" );
        m_BottomRightLimit = transform.FindDeepChild( "BottomRightTransform" );
    }


}
