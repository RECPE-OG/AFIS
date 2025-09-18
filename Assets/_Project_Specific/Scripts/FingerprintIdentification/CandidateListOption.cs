using UnityEngine;
using UnityEngine.UI;
using RGVA;
using TMPro;
using Sirenix.OdinInspector;

namespace FingerprintIdentification
{
    public class CandidateListOption : MonoBehaviour
    {
        [SerializeField, ReadOnly] private Image m_Image;
        [SerializeField, ReadOnly] private ClickableCandidateImage m_ImageScript;
        [SerializeField, ReadOnly] private TextMeshProUGUI m_TextLabel;
        [SerializeField, ReadOnly] private TextMeshProUGUI m_PercentText;

        [Button]
        public void SetRef()
        {
            m_Image = transform.FindDeepChild<Image>("ClickableFingerprintImage");
            m_ImageScript = transform.FindDeepChild<ClickableCandidateImage>("ClickableFingerprintImage");
            m_TextLabel = transform.FindDeepChild<TextMeshProUGUI>("Text Label");
            m_PercentText = transform.FindDeepChild<TextMeshProUGUI>("Percentage Text");
        }

        public void Initialize(Sprite i_fingerprintSprite, string i_fingerprintID, int i_ordinalNumber)
        {
            m_Image.sprite = i_fingerprintSprite;
            m_ImageScript.ID = i_fingerprintID;
            m_TextLabel.text = "Fingerprint " + i_ordinalNumber;
        }

        public void SetPercent( string i_Percent )
        {
            m_PercentText.text = i_Percent + "%";
        }
    }
}