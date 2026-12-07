using UnityEngine;

public class TestStuff : MonoBehaviour
{

    private float counter = 0.0f;
    private float limit = 2.0f;
    // Update is called once per frame
    void Update()
    {
        counter += Time.deltaTime;
        if(counter > limit)
        {
            counter = 0.0f;
            float randomStrength = Random.Range(0.05f, 0.1f);
            float randomDuration = Random.Range(0.25f, 0.4f);

            GlobalCameraShake.Shake(randomStrength, randomDuration);
        }
       
    }
}
