using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;

public class GameManager : MonoBehaviour
{
    //UI Element
    public LoadingScreen loadingScreen;

    public GameObject settingsPanel;
    public GameObject deathScreen;

    public PlayerController playerController;

    private bool sceneLoading;

    public GameObject testSoundPrefab;


    [ContextMenu("Kill Player")]
    void Kill()
    {
        playerController.GetComponent<HealthManager>().TakeDamage(600);
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController.GetComponent<HealthManager>().OnDeath += OnDeath;
        
        sceneLoading = false;

        loadingScreen.FadeOut();

        AudioListener.volume = PlayerPrefs.GetFloat("Global Volume");
    }

    private void OnDisable()
    {
        //playerController.GetComponent<HealthManager>().OnDeath += OnDeath;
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

        //Test sound
        if (Input.GetKeyDown(KeyCode.L))
        {
            Instantiate(testSoundPrefab, transform.position, Quaternion.identity);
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
    
    public void ReloadScene()
    {
        if (sceneLoading)
            return;
        
        sceneLoading = true;
        
        loadingScreen.sceneID = SceneManager.GetActiveScene().buildIndex;
        loadingScreen.FadeIn();
        loadingScreen.LoadScene();
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1.0f;
    }

    private void OnDeath()
    {
        playerController.canLook = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0.0f;
        deathScreen.SetActive(true);
    }
}
