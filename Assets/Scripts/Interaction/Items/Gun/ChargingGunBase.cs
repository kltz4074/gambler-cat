using System;
using UnityEngine;
using UnityEngine.InputSystem;

public abstract class ChargingGunBase : MonoBehaviour
{
    [SerializeField] protected GunItem gunItem = null;
    [SerializeField] protected GunItemData gunData = null;
    [SerializeField] public InputActionReference chargeGunInput;

    private bool isPerforming = false;
    
    private void OnEnable()
    {
        if (chargeGunInput != null)
        {
            chargeGunInput.action.Enable();
            chargeGunInput.action.started += OnInputActionStarted;
            chargeGunInput.action.canceled += OnInputActionCanceled;
        }
    }

    private void OnDisable()
    {
        if (chargeGunInput != null)
        {
            chargeGunInput.action.started -= OnInputActionStarted;
            chargeGunInput.action.canceled -= OnInputActionCanceled;
            chargeGunInput.action.Disable();
            isPerforming = false;
        }
    }

    private void OnInputActionStarted(InputAction.CallbackContext context) => isPerforming = true;
    private void OnInputActionCanceled(InputAction.CallbackContext context) => isPerforming = false;

    private void Update()
    {
        if (isPerforming && gunItem.Grabbed)
            ChargeGun();
    }

    protected abstract void ChargeGun();
}
