using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScreen : MonoBehaviour
{
    [SerializeField] private GameManager gameManager = null;

    public void Retry()
    {
        gameManager.ReloadScene();
        gameObject.SetActive(false);
    }
    
    public void ExitToMainMenu()
    {
        gameManager.ExitToMenu();
        gameObject.SetActive(false);
    }
}
