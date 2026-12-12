using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class Door : MonoBehaviour
{
    private Animator animator = null;
    private PlayerController player = null;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        player = FindFirstObjectByType<PlayerController>();
    }

    [ContextMenu("Open")]
    public void Open()
    {
        float dot = Vector3.Dot(transform.right, player.transform.position - transform.position);
        animator.SetInteger("Action", dot >= 0 ? 1 : 2);
    }

    [ContextMenu("Close")]
    public void Close()
    {
        animator.SetInteger("Action", 0);
    }
}
