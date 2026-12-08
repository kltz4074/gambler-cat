using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    public string sceneName;

    public void LoadScene()
    {
        SceneManager.LoadScene(sceneName);
    }

    public void FadeIn()
    {
        animator.Play("LoadingScreen_FadeIn");
    }

    public void FadeOut()
    {
        animator.Play("LoadingScreen_FadeOut");
    }
}
