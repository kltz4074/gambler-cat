using UnityEngine;
using UnityEngine.InputSystem;

public class ItemBase : Interactable
{
    [SerializeField] public Item ScItem;
    [SerializeField] public InputActionReference activateItem;

    [HideInInspector] public bool Grabbed;

    private bool _isActivated;
    private bool isHolding = false;

    private void OnEnable()
    {
        if (activateItem != null)
        {
            activateItem.action.Enable();
            activateItem.action.performed += OnInputActionPerformed;
            activateItem.action.started += OnInputActionStarted;
            activateItem.action.canceled += OnInputActionCanceled;
        }
    }

    private void OnDisable()
    {
        if (activateItem != null)
        {
            activateItem.action.Disable();
            activateItem.action.performed -= OnInputActionPerformed;
            activateItem.action.started -= OnInputActionStarted;
            activateItem.action.canceled -= OnInputActionCanceled;
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (activateItem == null || activateItem.action == null)
        {
            _isActivated = false;
            return;
        }

        _isActivated = activateItem.action.IsPressed();
        
        if (isHolding)
            OnHolding();
    }

    
    private void OnInputActionPerformed(InputAction.CallbackContext context)
    {
        if (Grabbed && Time.timeScale > 0f)
        {
            OnActivated();
        }
    }
    
    private void OnInputActionStarted(InputAction.CallbackContext obj)
    {
        if (!Grabbed || Time.timeScale == 0f)
            return;
        
        isHolding = true;
    }
    
    private void OnInputActionCanceled(InputAction.CallbackContext obj)
    {
        if (!Grabbed)
            return;
        
        isHolding = false;
    }

    public bool IsItemEnabled => _isActivated;
    public override void OnInteract() { Debug.Log($"Picked up {ScItem.name}"); }
    public virtual void OnActivated() { Debug.Log($"Activated {ScItem.name}"); }
    public virtual void OnHolding() {}

    public virtual void OnItemUpdate() { }

    public virtual void OnDrop() { Debug.Log($"Dropped {ScItem.name}"); }
}
