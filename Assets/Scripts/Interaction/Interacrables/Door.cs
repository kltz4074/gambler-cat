using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class Door : Interactable
{
    private bool isOpen;
    private Animator animator = null;
    private PlayerController player = null;
    private InteractableObject interactableScript;

    private Collider physicsCollider;

    private bool isActive;

    private void Awake()
    {
        isActive = false;
        physicsCollider = GetComponent<BoxCollider>();
        animator = GetComponent<Animator>();
        player = FindFirstObjectByType<PlayerController>();
        interactableScript = GetComponent<InteractableObject>();
    }

    public override void OnInteract()
    {
        interactableScript.isActive = !interactableScript.isActive;
    }

    private void Update()
    {
        if (!isActive && interactableScript.isActive)
        {
            interactableScript.isActive = false;

            if (isOpen)
            {
                physicsCollider.isTrigger = false;
                isOpen = false;
                Close();
            }
            else
            {
                physicsCollider.isTrigger = true ;
                isOpen = true;
                Open();
            }
        }
    }

    
    [ContextMenu("Open")]
    public void Open()
    {
        isActive = true;

        Debug.Log("Door opens.");
        Vector3 directionToPlayer = player.transform.position - transform.position;

        float dot = Vector3.Dot(transform.forward, directionToPlayer);

        if (dot >= 0)
        {
            Debug.Log("Door opens positive.");
            animator.Play("Door_OpenPositive");
        }
        else
        {
            Debug.Log("Door opens negative.");
            animator.Play("Door_OpenNegative");
        }
    }

    [ContextMenu("Close")]
    public void Close()
    {
        isActive = true;

        Debug.Log("Door opens.");
        Vector3 directionToPlayer =player.transform.position - transform.position;

        float dot = Vector3.Dot(transform.forward, directionToPlayer);

        if (dot >= 0)
        {
            Debug.Log("Door closes positive.");
            animator.Play("Door_CloseNegative");
        }
        else
        {
            Debug.Log("Door closes negative.");
            animator.Play("Door_ClosePositive");
        }
    }

    public void ChangeToNotActive()
    {
        isActive = false;
    }
}
