using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    public int sceneID;

    public void LoadScene()
    {
        SceneManager.LoadScene(sceneID);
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
