using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using RGVA;
using Sirenix.OdinInspector;

public class TipsUiHandler : MonoBehaviour
{
    [SerializeField, ReadOnly] private Button m_Next;
    [SerializeField, ReadOnly] private Button m_Previous;
    [SerializeField, ReadOnly] private TextMeshProUGUI m_Tip;

    private int currentIndex = 0;
    private List<string> Tips => Managers.Instance.GetTips();

    [Button]
    private void SetRef()
    {
        m_Next = transform.FindDeepChild<Button>("Next");
        m_Previous = transform.FindDeepChild<Button>("Previous");
        m_Tip = transform.FindDeepChild<TextMeshProUGUI>("Tip");
    }

    private void Awake()
    {
        m_Next.onClick.AddListener(OnNext);
        m_Previous.onClick.AddListener(OnPrevious);
    }

    private void Start()
    {
        currentIndex = Random.Range(0, Tips.Count);
        SetTip();
    }

    private void OnNext()
    {
        currentIndex++;
        if (currentIndex >= Tips.Count)
        {
            currentIndex = 0;
        }
        SetTip();
    }

    private void OnPrevious()
    {
        currentIndex--;
        if (currentIndex <= -1)
        {
            currentIndex = Tips.Count - 1;
        }
        SetTip();
    }

    private void SetTip()
    {
        m_Tip.text = Tips[currentIndex];
    }
}
