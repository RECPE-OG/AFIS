using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.UI;


namespace FingerprintIdentification
{ 
    public class ContinueTutorialButton : ContinueButton
    {
        public GameObject MessageBox;

        [Header("References - Child Class")] 
        [SerializeField, ReadOnly] private Button m_Button;

        [Button]
        protected override void SetRef()
        {
            base.SetRef();
            m_Button = GetComponent<Button>();
        }

        public void OnClick()
        {
            TutorialManager.Instance.Next();
            MessageBox.SetActive( false );

            RGVA.Sound.SoundManager.Instance.PlayButtonFx();
        }

        private void OnEnable()
        {
            m_Button.onClick.AddListener( OnClick );
        }

        private void OnDisable()
        {
            m_Button.onClick.RemoveAllListeners();
        }
    }
}