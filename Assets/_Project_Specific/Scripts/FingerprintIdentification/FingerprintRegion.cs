using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using Sirenix.OdinInspector;
using RGVA;

namespace FingerprintIdentification
{
    public class FingerprintRegion : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public string Name;
        //public string regionID;
        public int ID;
        public ePlotNames PlotName;
        public eFingerprintTypes FPrintType;

        public bool isCorrect;

        [BoxGroup("Settings"), SerializeField] private Color m_DefaultColor;
        [BoxGroup("Settings"), SerializeField] private Color m_LabeledColor;

        [BoxGroup("References"), SerializeField, ReadOnly] private TextMeshProUGUI m_LabelText;
        [BoxGroup("References"), SerializeField, ReadOnly] private Image[] m_Images;

        [BoxGroup("Assets"), SerializeField] private Sprite m_DefaultSprite;
        [BoxGroup("Assets"), SerializeField] private Sprite m_TransparentSprite;

        private bool m_IsChecked;
        private Image m_plotImage;
        


        #if UNITY_EDITOR
        [Button]
        private void SetRef()
        {
            m_LabelText = transform.FindDeepChild<TextMeshProUGUI>( "PlotNameText" );
            m_Images = GetComponentsInChildren<Image>();
        }

        [Button]
        private void SetVariables()
        {
            ID = int.Parse( name.Replace( "r (", "" ).Replace( ")", "" ) );
            if( transform.parent != null )
                FPrintType = transform.parent.GetComponent<FingerprintScript>().Type;
        }

        private void OnValidate()
        {
            // SetVariables();
        }
        #endif

        private void Start()
        {
            //if (regionID == "") regionID = name;
        }

        private void OnTriggerEnter2D(Collider2D i_collision)
        {

            if (!m_IsChecked)
            {
                m_IsChecked = true;

                Plot plot = i_collision.attachedRigidbody.gameObject.GetComponent<Plot>();
                m_plotImage = plot.transform.GetComponent<Image>();

                if (plot.transform == null)
                {
                    Debug.LogError("unable to get plot script");
                    return;
                }

                // check if answer is correct
                if (plot.Name.ToLower().CompareTo(Name.ToLower()) == 0)
                {
                    isCorrect = true;
                    // print(name + ": correct (" + Name.ToLower() + ", " + plot.Name.ToLower() + ")");
                }
                else
                {
                    isCorrect = false;
                    // print(name + ": incorrect(" + Name.ToLower() + ", " + plot.Name.ToLower() + ")");
                }

            }
            else
            {
                // if more than 2 plots are placed on the same region, mark as wrong answer
                isCorrect = false;
                // print(name + ": incorrect, duplicate plots");
            }
        }

        public void Mark()
        {
            if (isCorrect) m_plotImage.color = Color.green;
        }

        public void ChangeColor( bool i_IsLabeled )
        {
            Color l_colorToApply = m_DefaultColor;
            if( i_IsLabeled )
                l_colorToApply = m_LabeledColor;

            for (int i = 0; i < m_Images.Length; i++)
            {
                l_colorToApply.a = m_Images[ i ].color.a;
                m_Images[ i ].color = l_colorToApply;                
            }
        }



        public void OnPointerClick(PointerEventData eventData)
        {
            GameManager.Instance.PromptForLabelInput( ID, FPrintType, SetLabelAndColor );
        }

        private void SetLabelAndColor( string i_Label )
        {
            string label = i_Label;
            bool isLabeled = true;
            if( label.ToLower().Equals("none") )
            {
                label = "Unlabeled";
                isLabeled = false;
            }

            m_LabelText.text = label.Replace( "_", " " );
            ChangeColor( isLabeled );
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            m_LabelText.transform.parent.gameObject.SetActive( true );
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            m_LabelText.transform.parent.gameObject.SetActive( false );
        }

        public void SetHighlightVisibility( bool i_IsOn )
        {
            for (int i = 0; i < m_Images.Length; i++)
            {
                m_Images[ i ].sprite = i_IsOn ? m_DefaultSprite : m_TransparentSprite;
            }
        }
    }
}
