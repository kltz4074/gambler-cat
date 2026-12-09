using UnityEngine;

public class SoundEffect : MonoBehaviour
{
    [SerializeField]
    AudioSource audioSource;

    // Update is called once per frame
    void Update()
    {
        if (!audioSource.isPlaying)
            Destroy(gameObject);
    }
}
