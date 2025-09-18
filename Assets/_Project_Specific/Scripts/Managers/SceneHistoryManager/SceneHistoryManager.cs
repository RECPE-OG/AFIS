using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using RGVA;


public class SceneHistoryManager : MonoBehaviour
{

    [SerializeField, ReadOnly] private QuitUiHandler m_QuitUiHandler;

    private bool isUiOpen = false;

    [Button]
    private void SetRef()
    {
        m_QuitUiHandler = transform.FindDeepChild<QuitUiHandler>("QuitUiHandler");
    }

    private void OnEnable()
    {
        m_QuitUiHandler.OnOk += OnOk;
    }

    private void OnOk()
    {
        switch (Managers.Instance.GetLoadingManager().CurrentScene)
        {
            case eSceneNames.AFISMain:
                Managers.Instance.GetLoadingManager().LoadScene(eSceneNames.AFISMainMenu);
                break;
            case eSceneNames.AFISTheory:
                Managers.Instance.GetLoadingManager().LoadScene(eSceneNames.AFISMainMenu);
                break;
            case eSceneNames.AFISTutorial:
                Managers.Instance.GetLoadingManager().LoadScene(eSceneNames.AFISMainMenu);
                break;
            case eSceneNames.AFISPregameTutorial:
                Managers.Instance.GetLoadingManager().LoadScene(eSceneNames.AFISMainMenu);
                break;
            case eSceneNames.AFISMainMenu:
                Application.Quit();
                break;
        }
    }

    private void Update()
    {
        if (Managers.Instance.GetLoadingManager().CurrentScene == eSceneNames.LoadingScreen)
            return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isUiOpen)
            {
                m_QuitUiHandler.Open(Managers.Instance.GetLoadingManager().CurrentScene == eSceneNames.AFISMainMenu);
                isUiOpen = true;
            }
            else
            {
                m_QuitUiHandler.Close();
                isUiOpen = false;
            }
           
        }
    }
}
