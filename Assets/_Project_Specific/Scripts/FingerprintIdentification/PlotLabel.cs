using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using RGVA;
using Sirenix.OdinInspector;

namespace FingerprintIdentification
{
    public class PlotLabel : MonoBehaviour
    {
        public string LabelName;

        [Header("References")]
        [SerializeField, ReadOnly] private TextMeshProUGUI m_LabelText;

        [Button]
        void SetRef()
        {
            m_LabelText = transform.FindDeepChild<TextMeshProUGUI>( "Label Text" );
        }

        // Start is called before the first frame update
        void Start()
        {
            m_LabelText.text = LabelName;
            gameObject.SetActive( false );
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}