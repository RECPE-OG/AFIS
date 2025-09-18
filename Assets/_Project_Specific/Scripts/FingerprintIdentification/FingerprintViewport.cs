using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FingerprintIdentification 
{
    public class FingerprintViewport : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        public void OnPointerDown(PointerEventData eventData)
        {
          
        }

        public void OnPointerUp(PointerEventData eventData)
        {

        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            FingerprintController.Instance.SetFingerprint(GetComponentInChildren<FingerprintScript>().transform);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            FingerprintController.Instance.ClearFingerprint(GetComponentInChildren<FingerprintScript>().transform);
        }
    }

}

