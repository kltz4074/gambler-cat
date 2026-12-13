using UnityEngine.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform objectParent;
    [SerializeField] private InteractionSystemCursor cursor;
    [Header("Interaction")]
    [SerializeField] private float interactionRange = 3f;
    [SerializeField] private string interactableTag = "Interactable";
    [Header("Holding")]
    [SerializeField] private Vector3 defaultHoldOffset = new Vector3(0.5f, -0.5f, 2f);

    [Header("Input")]
    [SerializeField] private InputActionReference interactActionReference;
    [SerializeField] private InputActionReference dropActionReference;
    [SerializeField] private InputActionReference triggerItemReference;

    private InputAction interactAction;
    private InputAction dropAction;
    private InputAction triggerItemAction;

    private ItemBase holdingItem;
    private Collider playerCollider;


    private void Awake()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        playerCollider = GetComponent<Collider>();

        interactAction = interactActionReference.action;
        dropAction = dropActionReference?.action;
        triggerItemAction = triggerItemReference.action;
    }

    private void OnEnable()
    {
        interactAction.Enable();
        //dropAction.Enable();
        dropAction.Disable();
        triggerItemAction.Enable();
    }

    private void OnDisable()
    {
        interactAction.Disable();
        dropAction.Disable();
        triggerItemAction.Disable();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (dropAction.triggered)
        {
            DropCurrentItem();
        }

        HandleInteraction();
    }

    private void LateUpdate()
    {
        if (holdingItem != null)
        {
            objectParent.transform.localPosition = GetHoldPosition();
            objectParent.transform.localRotation = GetHoldRotation();
            
            holdingItem.transform.position = objectParent.position;
            holdingItem.transform.rotation = Quaternion.Lerp(
                holdingItem.transform.rotation,
                objectParent.rotation,
                Time.deltaTime * holdingItem.ScItem.RotationSpeed
            );
        }
    }

    private void HandleInteraction()
    {
        Interactable interactable = GetLookedInteractable();

        bool canInteract = interactable != null;
        cursor.UpdateCursor(canInteract);

        if (!canInteract)
            return;

        if (!interactAction.WasPressedThisFrame())
            return;

        if (interactable is ItemBase item)
        {
            if (holdingItem != null)
                return;
  
            PickupItem(item);
        } else if (interactable is Interactable)
        {
            interactable.OnInteract();
        }
    }    

    private Interactable GetLookedInteractable()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f));

        if (!Physics.Raycast(
                ray,
                out RaycastHit hit,
                interactionRange))
            return null;

        if (!hit.collider.TryGetComponent(out Interactable interactable))
            return null;

        return interactable;
    }
    private void PickupItem(ItemBase item)
    {


        Rigidbody rb = item.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }


        Collider itemCollider = item.GetComponent<Collider>();
        if (itemCollider != null && playerCollider != null)
        {
            Physics.IgnoreCollision(itemCollider, playerCollider, true);
            itemCollider.enabled = false;
        }

        if (item.tag != interactableTag)
        {
            return;
        }


        holdingItem = item;
        item.OnInteract();

        holdingItem.Grabbed = true;
    }

    private Vector3 GetHoldPosition()
    {
        if (holdingItem != null && holdingItem.ScItem != null && holdingItem.ScItem.isCustomPlaceable)
        {
            return new Vector3(holdingItem.ScItem.InHandPos.x, holdingItem.ScItem.InHandPos.y, holdingItem.ScItem.holdDistance);
        }

        return defaultHoldOffset;
    }

    private Quaternion GetHoldRotation()
    {
        if (holdingItem != null && holdingItem.ScItem != null && holdingItem.ScItem.isCustomPlaceable)
        {
            return Quaternion.Euler(holdingItem.ScItem.InHandRot);
        }

        return Quaternion.identity;
    }

    public void DropCurrentItem()
    {
        if (holdingItem == null)
            return;

        holdingItem.OnDrop();
        holdingItem.Grabbed = false;

        Collider itemCollider = holdingItem.GetComponent<Collider>();
        if (itemCollider != null && playerCollider != null)
        {
            Physics.IgnoreCollision(itemCollider, playerCollider, false);
            itemCollider.enabled = true;
        }

        holdingItem.transform.SetParent(null);
        Rigidbody rb = holdingItem.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            if (!rb.isKinematic)
                rb.linearVelocity = playerCamera.transform.forward * holdingItem.ScItem.throwForce;
        }

        holdingItem = null;
    }
}
