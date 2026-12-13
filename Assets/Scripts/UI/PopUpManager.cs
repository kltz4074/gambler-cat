using System;
using UnityEngine;

public class PopupManager : MonoBehaviour
{
    [SerializeField] private PopupText popupPrefab;
    [SerializeField] private RectTransform container;
    [SerializeField] private float timeVisible = 1.5f;
    [SerializeField] private float fadeTime = 0.75f;
    [SerializeField] private int maxPopups = 6;

    [SerializeField] private bool doTest = false;

    private void Start()
    {
        if (!doTest)
            return;
        
        Show("Hello World");
        Show("Lorem Ipsum ================================================");
    }

    public void Show(string message)
    {
        if (container.childCount >= maxPopups)
            Destroy(container.GetChild(0).gameObject);

        PopupText popup = Instantiate(popupPrefab, container);
        popup.Show(message, timeVisible, fadeTime);
    }
}