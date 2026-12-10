using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class SelectButtonOnHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private TextMeshProUGUI text;

    private string baseText = null;
    
    private void Awake()
    {
        baseText = text.text;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        text.SetText("> " + baseText);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        text.SetText(baseText);
    }
}
