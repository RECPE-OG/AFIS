using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TutorialImageSection : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        print("eeeeeeeee");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        print("xxxxxxxxxxxx");
    }
}
