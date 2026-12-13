using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    public int sceneID;
    private bool loading;

    private void Awake()
    {
        animator.updateMode = AnimatorUpdateMode.UnscaledTime;
    }

    public void LoadScene()
    {
        if (loading)
            return;

        loading = true;
        StartCoroutine(LoadSceneWhenReady());
    }

    private IEnumerator LoadSceneWhenReady()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneID);
        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f)
            yield return null;

        Time.timeScale = 1f;
        AudioListener.pause = false;
        operation.allowSceneActivation = true;
    }

    public void FadeIn()
    {
        animator.SetTrigger("FadeIn");
    }

    public void FadeOut()
    {
        animator.SetTrigger("FadeOut");
    }
}
