using UnityEngine;

public class ChargingGun_Code : ChargingGunBase
{
    [Space]
    [SerializeField] private float chargeRate = 1f;
    
    protected override void ChargeGun()
    {
        gunItem.currentCharge += chargeRate * Time.deltaTime;
        Debug.Log("Current Gun Charge : " + gunItem.currentCharge);
    }
}
