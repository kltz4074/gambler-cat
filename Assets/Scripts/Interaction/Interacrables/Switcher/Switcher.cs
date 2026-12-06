using UnityEngine;

public class Switcher : Interactable
{
    [SerializeField] private GameObject switchObject;
    [SerializeField] private SwitchingObject switchInteractedObject;

    [SerializeField] private Quaternion switchRotation;

    [SerializeField] private float switchingSpeed = 10;
    [SerializeField] public bool isActive = false;

    private Quaternion turnedOffRotation;
    private Quaternion targetSwitchRotation;

    public override void OnInteract()
    {
        isActive = !isActive;
    }

    private void Start()
    {
        switchInteractedObject.isEnabled = isActive;
        turnedOffRotation = switchObject.transform.rotation;
    }

    private void Update()
    {
        if (isActive)
        {
            targetSwitchRotation = switchRotation;
        } else {
            targetSwitchRotation = turnedOffRotation;
        }
        switchInteractedObject.isEnabled = isActive;
        
        switchObject.transform.rotation = Quaternion.Lerp(
            switchObject.transform.rotation,
            targetSwitchRotation,
            switchingSpeed * Time.deltaTime
        );
    }
}
