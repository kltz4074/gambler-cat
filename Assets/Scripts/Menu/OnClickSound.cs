using UnityEngine;
using UnityEngine.InputSystem;

public class OnClickSound : MonoBehaviour
{
    [SerializeField] private InputActionReference clickAction;
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioSource playerClickAudioSource;

    [SerializeField] public bool CanClick = true;

    private void OnEnable()
    {
        clickAction.action.Enable();
    }

    private void OnDisable()
    {
        clickAction.action.Disable();
    }

    private void Awake()
    {
        clickAction.action.performed += playClickSound;
    }
    private void playClickSound(InputAction.CallbackContext context)
    {
        if (playerClickAudioSource.clip != clickAction)
            playerClickAudioSource.clip = clickSound;

        if (!CanClick) return;

        playerClickAudioSource.Play();
    }
}
