using UnityEngine;
using UnityEngine.UI;
using RGVA;
using Sirenix.OdinInspector;

namespace FingerprintIdentification
{
    public class MainMenuUiHandler : MonoBehaviour
    {
        [SerializeField, ReadOnly] private Button m_PlayButton;
        [SerializeField, ReadOnly] private Button m_TutorialButton;
        [SerializeField, ReadOnly] private Button m_TheoryButton;

        [Button]
        private void SetRef()
        {
            m_PlayButton = transform.FindDeepChild<Button>("PlayButton");
            m_TutorialButton = transform.FindDeepChild<Button>("TutorialButton");
            m_TheoryButton = transform.FindDeepChild<Button>("TheoryButton");
        }

        private void OnEnable()
        {
            m_PlayButton.onClick.AddListener(OnPlay);
            m_TutorialButton.onClick.AddListener(OnTutorial);
            m_TheoryButton.onClick.AddListener(OnTheory);
        }

        private void OnDisable()
        {
            m_PlayButton.onClick.RemoveListener(OnPlay);
            m_TutorialButton.onClick.RemoveListener(OnTutorial);
            m_TheoryButton.onClick.RemoveListener(OnTheory);
        }

        private void OnPlay()
        {
            Managers.Instance.GetLoadingManager().LoadScene(eSceneNames.AFISPregameTutorial);
        }
        private void OnTutorial()
        {
            Managers.Instance.GetLoadingManager().LoadScene(eSceneNames.AFISTutorial);
        }

        private void OnTheory()
        {
            Managers.Instance.GetLoadingManager().LoadScene(eSceneNames.AFISTheory);
        }
    }

}