using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;
using RGVA;
using Sirenix.OdinInspector;

public class Loading : MonoBehaviour
{
    private LoadingManager m_LoadingManager => Managers.Instance.GetLoadingManager();

    private void Awake()
    {
        LoadingUiHandler.Instance.Set(0.001f, 1);
        m_LoadingManager.GetLoadingFadeUiHandler().FadeIn().OnComplete(() => StartCoroutine(LoadScene()) );
    }

    IEnumerator LoadScene()
    {
        yield return new WaitForSeconds(2f);
        bool isFadinggOut = false;
        AsyncOperation operation = SceneManager.LoadSceneAsync(m_LoadingManager.GetSceneToLoad().ToString());
        operation.allowSceneActivation = false;
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / .9f);
            LoadingUiHandler.Instance.Set(progress, 1f);
            if (progress >= 1 && !isFadinggOut)
            {
                isFadinggOut = true;
                m_LoadingManager.GetLoadingFadeUiHandler().FadeOut().OnComplete(() =>
                {
                    m_LoadingManager.CurrentScene = m_LoadingManager.GetSceneToLoad();
                    operation.allowSceneActivation = true;
                    m_LoadingManager.GetLoadingFadeUiHandler().FadeIn();
                });
            }
            yield return null;
        }
    }
}
