using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using RGVA;
using Sirenix.OdinInspector;

namespace FingerprintIdentification
{
    public class Plot : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public string Name;
        public Image Image;

        [SerializeField, ReadOnly] private GameObject m_InputPanel;
        [SerializeField, ReadOnly] private TMP_InputField m_InputField;
        [SerializeField, ReadOnly] private Transform m_LabelPositionTransform;
        [SerializeField, ReadOnly] private Transform m_PlotLabel;
        [SerializeField, ReadOnly] private TextMeshProUGUI m_PlotName;

        private bool isPlaced;

        [Button]
        public void SetRef()
        {
            m_InputPanel = transform.FindDeepChild("InputForm").gameObject;
            m_InputField = GetComponentInChildren<TMP_InputField>();
            Image = GetComponent<Image>();

            m_LabelPositionTransform = transform.FindDeepChild("LabelTransform").transform;
            m_PlotLabel = transform.FindDeepChild("PlotLabel").transform;
            m_PlotName = transform.FindDeepChild("PlotNameText").GetComponent<TextMeshProUGUI>();
        }

        private void Start()
        {
            m_InputPanel.transform.SetParent(GameManager.Instance.MainCanvas);
            m_InputPanel.transform.localScale = Vector3.one;

            m_PlotLabel.transform.SetParent(GameManager.Instance.MainCanvas);
            m_PlotLabel.transform.localScale = Vector3.one;
            m_PlotLabel.gameObject.SetActive( false );

            m_InputField.Select();
            m_InputField.ActivateInputField();
        }
        public void SetInteractability(bool i_isClickable)
        {
            Image.raycastTarget = i_isClickable;
        }

        #region Events
        public void OnInputFinished()
        {
            m_InputPanel.SetActive(false);

            // Set name if there's input. Otherwise, delete plot.
            if (m_InputField.text.Length > 0)
            { 
                Name = m_InputField.text;
                m_PlotName.text = Name;
                isPlaced = true;
            }
            else
            { 
                Destroy(gameObject);
            }
        }

        public void OnPointerClick(PointerEventData i_pointerEventData)
        {
            if (PlayerInputManager.Instance.InputMode == eInputModes.RemovePlot)
            {
                Destroy(m_PlotLabel.gameObject);
                Destroy(gameObject);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if( isPlaced )
            { 
                m_PlotLabel.transform.position = m_LabelPositionTransform.position;
                m_PlotLabel.gameObject.SetActive( true );
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            m_PlotLabel.gameObject.SetActive( false );
        }
        #endregion
    }
}