using UnityEngine;

public class ChargingGun_Code : ChargingGunBase
{
    protected override void ChargeGun()
        => gunData.AddCharge(gunData.chargeRate * Time.deltaTime);
}
