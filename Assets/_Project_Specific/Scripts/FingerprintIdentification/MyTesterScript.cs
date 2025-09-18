using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;


public class MyTesterScript : MonoBehaviour
{ 

    //public ToggleGroup tg;

    public Vector2 AnchoredPosition;
    public Vector2 SizeDelta;
    public Vector2 AnchoredMin;
    public Vector2 AnchoredMax;

    private RectTransform rt;



    private void Start()
    {
        rt = transform as RectTransform;

        //if( tg.AnyTogglesOn() )
        //{ 
        //    List<Toggle> ts = new List<Toggle>( tg.ActiveToggles() );
        //    print( ts[ 0 ].name );
        //}
    }

    private void Update()
    {
        AnchoredPosition = rt.anchoredPosition;
        SizeDelta = rt.sizeDelta;
        
        AnchoredMax = rt.anchorMax;
        AnchoredMin = rt.anchorMin;


    }



    //public float zoomRate;

    //private void OnMouseOver()
    //{
    //    print("over here");
    //    transform.localScale = transform.localScale + Vector3.one * Input.mouseScrollDelta.y;
    //}

    //private void OnMouseEnter()
    //{
    //    print("entered");
    //}

    //private void OnMouseExit()
    //{
    //    print("exited");
    //}

    //private void Update()
    //{
    //    if( EventSystem.current.IsPointerOverGameObject() )
    //    {
    //        print( "mouse hover" );
    //    }

    //    transform.localScale = transform.localScale + Vector3.one * Input.mouseScrollDelta.y * zoomRate;
    //}

    //public void OnPointerEnter(PointerEventData eventData)
    //{
    //    print("sdfsdfsdf");
    //}
}
