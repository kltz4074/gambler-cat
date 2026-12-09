using UnityEngine;

public class Recoil : MonoBehaviour
{
    [Header("Recoil per shot (degrees)")]
    [SerializeField] float recoilX = 2f; //Upward
    [SerializeField] float recoilY = 0.6f; //Sideways

    [Header("Feel")]
    [SerializeField] float snappiness = 20f;
    [SerializeField] float recoverySpeed = 0.25f;

    Vector3 currentRotation;
    Vector3 targetRotation;

    void Update()
    {
        // Target decays back to zero, current chases the target
        targetRotation = Vector3.Lerp(targetRotation, Vector3.zero, recoverySpeed * Time.deltaTime);
        currentRotation = Vector3.Slerp(currentRotation, targetRotation, snappiness * Time.deltaTime);
        transform.localRotation = Quaternion.Euler(currentRotation);
    }
    
    public void Fire()
        => targetRotation += new Vector3(-recoilX, Random.Range(-recoilY, recoilY), 0f);
}