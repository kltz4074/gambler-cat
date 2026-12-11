using UnityEngine;

public class InspectingGunCode : InspectingGunBase
{
    [SerializeField] private CrankLever crankLever = null;
    [SerializeField] private PlayerController player = null;
    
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
    }
}
