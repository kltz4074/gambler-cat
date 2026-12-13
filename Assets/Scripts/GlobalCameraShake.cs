using UnityEngine;
using System.Collections;

public class GlobalCameraShake : MonoBehaviour
{
    private static GlobalCameraShake instance;

    private Vector3 originalPosition;
    private Coroutine shakeCoroutine;

    private void Awake()
    {
        instance = this;
        originalPosition = transform.localPosition;
    }

    public static void Shake(float strength, float duration)
    {
        //If this script does not exist
        if (instance == null)
        {
            return;
        }

        //If coroutine is running
        if (instance.shakeCoroutine != null)
        {
            //Stop corotuine
            instance.StopCoroutine(instance.shakeCoroutine);

            //Make sure camera is at the original position
            instance.transform.localPosition = instance.originalPosition;
        }

        //If duration is a negative number, stop here
        if (duration <= 0f)
            return;

        //Start the coroutine and save it in a variable
        instance.shakeCoroutine =
            instance.StartCoroutine(instance.ShakeRoutine(strength, duration));
    }

    private IEnumerator ShakeRoutine(float strength, float duration)
    {
        float strengthMultiplier = 0.1f;

        //Shake progessively faster
        for(float t = 0.0f; t < duration / 2.0f; t += Time.deltaTime)
        {
            strengthMultiplier = Mathf.Lerp(0.1f, 1.0f, t * 2.0f);

            //Create offset
            float offsetX = Random.Range(-strength, strength);
            float offsetY = Random.Range(-strength, strength);

            Vector3 offset = new Vector3(offsetX, offsetY, 0.0f);

            //Teleport camera
            transform.localPosition += strengthMultiplier * offset;

            //Wait 1 frame
            yield return null;

            //Teleport camera to original position
            transform.localPosition = originalPosition;
        }

        //Shake progessively slower
        for (float t = 0.0f; t < duration / 2.0f; t += Time.deltaTime)
        {
            strengthMultiplier = Mathf.Lerp(1.0f, 0.1f, t * 2.0f);

            //Create offset
            float offsetX = Random.Range(-strength, strength);
            float offsetY = Random.Range(-strength, strength);

            Vector3 offset = new Vector3(offsetX, offsetY, 0.0f);

            //Teleport camera
            transform.localPosition += strengthMultiplier * offset;

            //Wait 1 frame
            yield return null;

            //Teleport camera to original position
            transform.localPosition = originalPosition;
        }

        transform.localPosition = originalPosition;
        shakeCoroutine = null;
    }
    
    public static void StopShake()
    {
        if (instance == null)
            return;

        if (instance.shakeCoroutine != null)
        {
            instance.StopCoroutine(instance.shakeCoroutine);
            instance.shakeCoroutine = null;
        }

        instance.transform.localPosition = instance.originalPosition;
    }
}
