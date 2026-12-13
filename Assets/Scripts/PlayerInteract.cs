using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public LayerMask interactableLayer;
    public float interactRange;
    
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, interactRange, interactableLayer))
            {
                Debug.Log("Player interacts with object.");
                InteractableObject interactableObject = hit.collider.GetComponent<InteractableObject>();
                interactableObject.isActive = true;
            }
        }
    }
}
