using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingManager : MonoBehaviour
{
    public eSceneNames MainMenuScene;

    public eSceneNames CurrentScene;

    [SerializeField] private eSceneNames m_SceneToLoad;
    [SerializeField, ReadOnly] private LoadingFadeUiHandler m_LoadingFadeUiHandler;

    [Button]
    private void SetRef()
    {
        m_LoadingFadeUiHandler = GetComponentInChildren<LoadingFadeUiHandler>();
    }

    private void Start()
    {
        CurrentScene = MainMenuScene;
    }

    public void LoadScene(eSceneNames i_SceneToLoad)
    {
        m_SceneToLoad = i_SceneToLoad;
        if (m_SceneToLoad == eSceneNames.LoadingScreen)
        {
            Debug.LogError("Cannot Load itself");
        }
        else
        {
            m_LoadingFadeUiHandler.FadeOut().OnComplete(() =>
            {
                CurrentScene = eSceneNames.LoadingScreen;
                SceneManager.LoadScene(eSceneNames.LoadingScreen.ToString());
            });
        }
    }

    public eSceneNames GetSceneToLoad() => m_SceneToLoad;
    public LoadingFadeUiHandler GetLoadingFadeUiHandler() => m_LoadingFadeUiHandler;
}
