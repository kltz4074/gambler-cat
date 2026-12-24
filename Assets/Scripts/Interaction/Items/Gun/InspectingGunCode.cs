using UnityEngine;
using System.Linq;
using System.Collections;

public class InspectingGunCode : InspectingGunBase
{
    private Coroutine colorChanging;

    [SerializeField] private CrankLever crankLever = null;
    [SerializeField] private PlayerController player = null;
    [SerializeField] private Material barMaterial;
    
    protected override void StartInspecting()
    {
        base.StartInspecting();
        
        crankLever.enabled = true;
        crankLever.OnNewAngleAdded += CrankLever_OnOnNewAngleAdded;

        player.canWalk = false;
        player.canSprint = false;
        player.canJump = false;
        player.canLook = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        
        player.StopMovement();
    }

    public override void EndInspecting()
    {
        base.EndInspecting();
        
        crankLever.OnNewAngleAdded -= CrankLever_OnOnNewAngleAdded;
        crankLever.enabled = false;
        
        player.canWalk = true;
        player.canSprint = true;
        player.canJump = true;
        player.canLook = true;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    
    private void CrankLever_OnOnNewAngleAdded(float angle)
    {
        gunData.AddCharge((Mathf.Abs(angle) / 360f) * gunData.chargeRate);

        int currentCharge = gunData.CurrentCharge;

        switch (currentCharge)
        {
            case 1: 
                Debug.Log("white");
                break;
            case 3:
                barMaterial.color = Color.yellow;
                break;
            case 6: 
                Debug.Log("purple");
                break;
        }
    }
}
