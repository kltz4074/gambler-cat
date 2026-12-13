using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class PopupText : MonoBehaviour
{
    [SerializeField] private TMP_Text label = null;

    private CanvasGroup group = null;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
    }

    public void InitializePopUp(string message, float timeVisible, float fadeTime)
    {
        label.text = message;
        group.alpha = 1f;
        StartCoroutine(FadeRoutine(timeVisible, fadeTime));
    }

    private IEnumerator FadeRoutine(float timeVisible, float fadeTime)
    {
        yield return new WaitForSeconds(timeVisible);

        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            group.alpha = 1f - Mathf.Clamp01(t / fadeTime);
            yield return null;
        }

        Destroy(gameObject);
    }
}