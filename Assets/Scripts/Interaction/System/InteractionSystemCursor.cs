using UnityEngine;
using UnityEngine.UI;

public class InteractionSystemCursor : MonoBehaviour
{
    public static InteractionSystemCursor Instance { get; private set; }

    [SerializeField] private Image cursor;

    [SerializeField] private Color notActiveColor;
    [SerializeField] private Color interactableColor;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning(
                "Another InteractionSystemCursor instance already exists.",
                gameObject
            );

            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void UpdateCursor(bool isInteractable)
    {
        if (cursor == null) return;

        cursor.color = isInteractable
            ? interactableColor
            : notActiveColor;
    }

    public void HideCursor(bool hide)
    {
        if (cursor == null)
        {
            return;
        }

        cursor.enabled = !hide;
    }
}