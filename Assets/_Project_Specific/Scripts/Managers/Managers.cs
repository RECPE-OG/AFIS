using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RGVA;
using Sirenix.OdinInspector;

public class Managers : Singleton<Managers>
{
    [SerializeField, ReadOnly] private LoadingManager m_LoadingManager;
    [SerializeField] private TipsScriptableObject m_Tips;

    [Button]
    private void SetRef()
    {
        m_LoadingManager = GetComponentInChildren<LoadingManager>();
    }

    public LoadingManager GetLoadingManager() => m_LoadingManager;
    public List<string> GetTips()
    {
        List<string> tips = new List<string>();
        if (m_Tips != null)
        {
            switch (m_Tips.TipToShow)
            {
                case TipType.All:
                    tips.AddRange(m_Tips.AfisTips);
                    tips.AddRange(m_Tips.ArFirearmsTips);
                    tips.AddRange(m_Tips.BulletMicroscopeTips);
                    tips.AddRange(m_Tips.CsiTips);
                    break;
                case TipType.Afis:
                    tips = m_Tips.AfisTips;
                    break;
                case TipType.ArFirearms:
                    tips = m_Tips.ArFirearmsTips;
                    break;
                case TipType.BulletMicroscope:
                    tips = m_Tips.BulletMicroscopeTips;
                    break;
                case TipType.Csi:
                    tips = m_Tips.CsiTips;
                    break;
            }
        }
        else
        {
            Debug.LogError("Tips not set");
        }
     
        return tips;
    }
}
