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

        player.canLook = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public override void EndInspecting()
    {
        base.EndInspecting();
        
        crankLever.OnNewAngleAdded -= CrankLever_OnOnNewAngleAdded;
        crankLever.enabled = false;
        
        player.canLook = true;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    
    private void CrankLever_OnOnNewAngleAdded(float angle)
    {
        gunData.AddCharge((Mathf.Abs(angle) / 360f) * gunData.chargeRate);
    }
}
