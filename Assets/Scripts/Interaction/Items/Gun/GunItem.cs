using System.Collections;
using UnityEngine;

public class GunItem : ItemBase
{
    [Space]
    [SerializeField] private GunItemData gunData = null;
    [SerializeField] private InspectingGunBase inspectingGunBase = null;
    [SerializeField] private Transform muzzle = null;
    [SerializeField] private Animator animator = null;
    
    [SerializeField] private SkinnedMeshRenderer rotationBar = null;
    [SerializeField] private SkinnedMeshRenderer chargeBar = null;
    
    [HideInInspector] public bool canShoot = true;
    private float bulletsInterval = 0;
    private bool bulletsIntervalResolved = true;

    private void Awake()
    {
        gunData.OnNewRotation += GunData_OnNewRotation;
        gunData.OnNewCharge += GunData_OnNewCharge;
        
        gunData.Initialize();
        bulletsInterval = 1f / gunData.FireRate;
    }

    private void OnDestroy()
    {
        gunData.OnNewRotation -= GunData_OnNewRotation;
        gunData.OnNewCharge -= GunData_OnNewCharge;
    }

    private void GunData_OnNewRotation(float obj)
    {
        rotationBar.SetBlendShapeWeight(0, obj * 100 / 6);
    }
    
    private void GunData_OnNewCharge(int obj)
    {
        chargeBar.SetBlendShapeWeight(0, obj * (100f / gunData.maxChargeBullet));
    }

    public override void OnHolding()
    {
        base.OnHolding();
        ShootBullet();
    }

    public override void OnDrop()
    {
        base.OnDrop();
        inspectingGunBase.EndInspecting();
    }

    public override void OnItemUpdate()
    {
        GetComponent<Renderer>().material.color = Color.Lerp(Color.red, Color.blue, Mathf.PingPong(Time.time, 1));
    }

    private void ShootBullet()
    {
        if (!canShoot || !bulletsIntervalResolved)
            return;
        
        ChargedBulletData bulletData = gunData.Shoot();
        if (bulletData == null)
            return;
        
        StartCoroutine(FireCooldownCoroutine());
        GunBullet bullet = Instantiate(gunData.bulletPrefab, muzzle.position, Quaternion.LookRotation(muzzle.forward));
        bullet.InitializeBullet(bulletData);
        animator.SetTrigger("Shoot");
    }

    private IEnumerator FireCooldownCoroutine()
    {
        bulletsIntervalResolved = false;
        yield return new WaitForSeconds(bulletsInterval);
        bulletsIntervalResolved = true;
    }

    
}