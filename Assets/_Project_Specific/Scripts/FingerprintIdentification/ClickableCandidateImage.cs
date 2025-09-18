using UnityEngine;
using UnityEngine.EventSystems;

namespace FingerprintIdentification 
{
    public class ClickableCandidateImage : MonoBehaviour, IPointerClickHandler
    {
        public string ID;

        public void OnPointerClick(PointerEventData i_pointerEventData)
        {
            GameManager.Instance.SetSelectedCandidate(ID);
            RGVA.Sound.SoundManager.Instance.PlayButtonFx();
        }
    }
}
