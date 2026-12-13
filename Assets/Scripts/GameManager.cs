using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //UI Element
    public LoadingScreen loadingScreen;

    public GameObject settingsPanel;
    public GameObject deathScreen;

    public PlayerController playerController;
    private GunItem gunItem = null;

    private bool sceneLoading;

    public GameObject testSoundPrefab;
    
    private List<AudioSource> audioSources = new();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController.GetComponent<HealthManager>().OnDeath += OnDeath;
        
        sceneLoading = false;

        loadingScreen.FadeOut();

        AudioListener.volume = PlayerPrefs.GetFloat("Global Volume");
        audioSources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None).ToList();
        gunItem = FindFirstObjectByType<GunItem>();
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
                audioSources.ForEach(audioSource => audioSource?.Pause());
                gunItem.canShoot = false;
            }
            else
            {
                playerController.canLook = true;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                Time.timeScale = 1.0f;
                audioSources.ForEach(audioSource => audioSource?.UnPause());
                gunItem.canShoot = true;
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
        audioSources.ForEach(audioSource => audioSource?.Stop());
        gunItem.canShoot = false;
    }
}
