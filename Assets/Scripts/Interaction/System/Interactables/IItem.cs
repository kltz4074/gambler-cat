using UnityEngine;
using UnityEngine.InputSystem;

public class ItemBase : Interactable
{
    [SerializeField] public Item ScItem;
    [SerializeField] public InputActionReference activateItem;

    [HideInInspector] public bool Grabbed;

    private bool _isActivated;

    private void OnEnable()
    {
        if (activateItem != null)
        {
            activateItem.action.Enable();
            activateItem.action.performed += OnInputActionPerformed;
        }
    }

    private void OnDisable()
    {
        if (activateItem != null)
        {
            activateItem.action.Disable();
            activateItem.action.performed -= OnInputActionPerformed;
        }
    }

    void Update()
    {
        if (activateItem == null || activateItem.action == null)
        {
            _isActivated = false;
            return;
        }

        _isActivated = activateItem.action.IsPressed();
    }

    
    private void OnInputActionPerformed(InputAction.CallbackContext context)
    {
        if (Grabbed)
        {
            OnActivated();
        }
    }

    public bool IsItemEnabled => _isActivated;
    public override void OnInteract() { Debug.Log($"Picked up {ScItem.name}"); }
    public virtual void OnActivated() { Debug.Log($"Activated {ScItem.name}"); }

    public virtual void OnItemUpdate() { }

    public virtual void OnDrop() { Debug.Log($"Dropped {ScItem.name}"); }
}
