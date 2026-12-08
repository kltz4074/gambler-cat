using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;

public class GameManager : MonoBehaviour
{
    //UI Element
    public LoadingScreen loadingScreen;

    public GameObject settingsPanel;

    public PlayerController playerController;

    private bool sceneLoading;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sceneLoading = false;

        loadingScreen.FadeOut();

        AudioListener.volume = PlayerPrefs.GetFloat("Global Volume");
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            settingsPanel.SetActive(!settingsPanel.activeSelf);

            if (settingsPanel.activeSelf)
            {
                playerController.canLook = false;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                Time.timeScale = 0.0f;
            }
            else
            {
                playerController.canLook = true;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                Time.timeScale = 1.0f;
            }
        }
    }

    public void ExitToMenu()
    {
        if (!sceneLoading)
        {
            Debug.Log("Exit to menu.");
            sceneLoading = true;
            Time.timeScale = 1.0f;
            loadingScreen.FadeIn();
            settingsPanel.SetActive(false);
        }
    }

}
