using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public LoadingScreen loadingScreen;
    public GameObject settingsPanel;
    public GameObject deathScreen;
    public PlayerController playerController;
    public GameObject testSoundPrefab;

    private HealthManager playerHealth;
    private bool sceneLoading;
    private bool playerDead;
    private CursorLockMode gameplayCursorLock;
    private bool gameplayCursorVisible;

    private void Start()
    {
        AudioListener.pause = false;
        AudioListener.volume = PlayerPrefs.GetFloat(Settings.GlobalVolumeKey, Settings.DefaultGlobalVolume);
        playerHealth = playerController.GetComponent<HealthManager>();
        playerHealth.OnDeath += OnDeath;
        loadingScreen.FadeOut();
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.OnDeath -= OnDeath;
    }

    private void Update()
    {
        if (sceneLoading || playerDead)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
            ToggleSettings();

        if (testSoundPrefab != null && Time.timeScale > 0f && Input.GetKeyDown(KeyCode.L))
            Instantiate(testSoundPrefab, transform.position, Quaternion.identity);
    }

    private void ToggleSettings()
    {
        if (settingsPanel.activeSelf)
        {
            settingsPanel.SetActive(false);
            Time.timeScale = 1f;
            AudioListener.pause = false;
            Cursor.lockState = gameplayCursorLock;
            Cursor.visible = gameplayCursorVisible;
            return;
        }

        gameplayCursorLock = Cursor.lockState;
        gameplayCursorVisible = Cursor.visible;
        ShowMenu(settingsPanel);
        AudioListener.pause = true;
    }

    public void ExitToMenu()
    {
        BeginSceneTransition(0);
    }

    public void ReloadScene()
    {
        BeginSceneTransition(SceneManager.GetActiveScene().buildIndex);
    }

    private void BeginSceneTransition(int sceneIndex)
    {
        if (sceneLoading)
            return;

        sceneLoading = true;
        Time.timeScale = 0.01f;
        settingsPanel.SetActive(false);
        deathScreen.SetActive(false);
        loadingScreen.sceneID = sceneIndex;
        loadingScreen.FadeIn();
    }

    private void OnDeath()
    {
        if (sceneLoading || playerDead)
            return;

        playerDead = true;
        GlobalCameraShake.StopShake();
        settingsPanel.SetActive(false);
        AudioListener.pause = false;
        ShowMenu(deathScreen);
    }

    private void ShowMenu(GameObject panel)
    {
        Time.timeScale = 0.01f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        panel.transform.SetAsLastSibling();
        panel.SetActive(true);
    }
}
