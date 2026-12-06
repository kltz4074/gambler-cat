using UnityEngine;

public class SWVent : SwitchingObject
{
    [SerializeField] private Vector3 ventEnabledOffset = new Vector3(0, 2, 0);
    [SerializeField] private float ventAnimationSpeed = 5f;

    private Vector3 ventStartPosition;
    private Vector3 targetVentPos;

    private void Start()
    {
        ventStartPosition = transform.position;
    }
    public void Update()
    {
        switch (isEnabled)
        {
            case true: 
                targetVentPos = ventStartPosition + ventEnabledOffset;
                break;

            case false:
                targetVentPos = ventStartPosition;
                break;
        }
        
        transform.position = Vector3.Lerp(
            transform.position,
            targetVentPos,
            Time.deltaTime * ventAnimationSpeed
        );
    }
}
