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

    private void Awake()
    {
        gunData.Initialize();
    }

    public override void OnActivated() // on Left mouse button pressed  (fire)
    {
        base.OnActivated();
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
        if (!canShoot)
            return;
        
        recoil?.Fire();
        ChargedBulletData bulletData = gunData.Shoot();
        GunBullet bullet = Instantiate(gunData.bulletPrefab, muzzle.position, Quaternion.LookRotation(muzzle.forward));
        bullet.InitializeBullet(bulletData, gunData.projectileSpeed);
        animator.SetTrigger("Shoot");
    }
    
}