using System.Collections;
using UnityEngine;

public class GunItem : ItemBase
{
    [Space]
    [SerializeField] private GunItemData gunData = null;
    [SerializeField] private InspectingGunBase inspectingGunBase = null;
    [SerializeField] private Recoil recoil = null;
    [SerializeField] private Transform muzzle = null;
    [SerializeField] private Animator animator = null;
    
    [HideInInspector] public bool canShoot = true;
    private float bulletsInterval = 0;
    private bool bulletsIntervalResolved = true;

    private void Awake()
    {
        gunData.Initialize();
        bulletsInterval = 1f / gunData.FireRate;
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
        
        StartCoroutine(FireCooldownCoroutine());
        recoil?.Fire();
        ChargedBulletData bulletData = gunData.Shoot();
        GunBullet bullet = Instantiate(gunData.bulletPrefab, muzzle.position, Quaternion.LookRotation(muzzle.forward));
        bullet.InitializeBullet(bulletData, gunData.projectileSpeed);
        animator.SetTrigger("Shoot");
    }

    private IEnumerator FireCooldownCoroutine()
    {
        bulletsIntervalResolved = false;
        yield return new WaitForSeconds(bulletsInterval);
        bulletsIntervalResolved = true;
    }

    
}