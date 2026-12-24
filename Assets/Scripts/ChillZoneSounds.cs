using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class ChillZoneSounds : MonoBehaviour
{

    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private float volumeWhenInside;
    [SerializeField] private string parameterName = "Monster";

    private Coroutine fadeCoroutine;
    private float oldVolume;

    private void Start()
    {
        audioMixer.GetFloat(parameterName, out oldVolume);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            audioMixer.GetFloat(parameterName, out oldVolume);
            ChangeVolume(parameterName, volumeWhenInside, 1);
        }    
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ChangeVolume(parameterName, oldVolume, 1f);
        }
    }

    private void ChangeVolume(string name, float targetVolume, float duration)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeVolume(name, targetVolume, duration));
    }


    private IEnumerator FadeVolume(string name, float targetVolume, float duration)
    {
        audioMixer.GetFloat(name, out float startVolume);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float volume = Mathf.Lerp(startVolume, targetVolume, elapsed / duration);

            audioMixer.SetFloat(name, volume);

            yield return null;
        }

    }
}
