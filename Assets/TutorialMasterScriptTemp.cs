using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialMasterScriptTemp : MonoBehaviour
{
    public GameObject trifurcationInfo;
    public GameObject bifurcationInfo;

    // Update is called once per frame
    void Update()
    {
        if( Input.GetKeyDown( KeyCode.Alpha1 ) )
        {
            trifurcationInfo.SetActive( true );
        }
        else if( Input.GetKeyDown( KeyCode.Alpha2 ) )
        {
            bifurcationInfo.SetActive( true );
        }
        else if( Input.GetKeyDown(KeyCode.Escape ) )
        {
            trifurcationInfo.SetActive( false );
            bifurcationInfo.SetActive( false );
        }
    }
}
