using UnityEngine;
using UnityEngine.SceneManagement;

public class Go2MenuScript : MonoBehaviour
{
    public void FinishTheGame()
    {
        SceneManager.LoadScene(0);
    }
}
