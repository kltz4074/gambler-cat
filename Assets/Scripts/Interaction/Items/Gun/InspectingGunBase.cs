using UnityEngine;
using UnityEngine.InputSystem;

public abstract class InspectingGunBase : MonoBehaviour
{
    [SerializeField] protected GunItem gunItem = null;
    [SerializeField] protected GunItemData gunData = null;
    [SerializeField] protected Animator animator = null;
    [SerializeField] public InputActionReference chargeGunInput;

    private bool isInspecting = false;
    
    private void OnEnable()
    {
        if (chargeGunInput != null)
        {
            chargeGunInput.action.Enable();
            chargeGunInput.action.performed += OnInputActionPerformed;
        }
    }

    private void OnDisable()
    {
        if (chargeGunInput != null)
        {
            chargeGunInput.action.performed -= OnInputActionPerformed;
            chargeGunInput.action.Disable();
            isInspecting = false;
        }
    }

    private void OnInputActionPerformed(InputAction.CallbackContext context)
    {
        if (!isInspecting && gunItem.Grabbed)
        {
            isInspecting = true;
            gunItem.canShoot = false;
            StartInspecting();
            animator.SetBool("IsInspecting", true);
        }
        else if (isInspecting && gunItem.Grabbed)
        {
            isInspecting = false;
            gunItem.canShoot = true;
            EndInspecting();
            animator.SetBool("IsInspecting", false);
        }
    }

    protected abstract void StartInspecting();
    protected abstract void EndInspecting();
}
