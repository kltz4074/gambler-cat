using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "GunItemData", menuName = "ScriptableObject/Item/GunItemData")]
public class GunItemData : ScriptableObject
{
    public event Action OnNewCharge;
    public event Action OnShoot;
    
    [field:SerializeField] public float FireRate { get; private set; } = 2f;
    [field:SerializeField] public GunBullet bulletPrefab { get; private set; }
    
    [field:SerializeField] public float projectileSpeed { get; private set; } = 0;
    
    [field:SerializeField] public List<ChargedBulletData> bulletsData { get; private set; } = new();
    
    [field:SerializeField] public float chargeRate { get; private set; } = 1f;
    
    private float currentCharge = 1;
    

    public void Initialize()
    {
        currentCharge = 1;
    }
    
    public ChargedBulletData Shoot()
    {
        ChargedBulletData chargeData = bulletsData.LastOrDefault(x => x.startingCharge <= currentCharge);
        currentCharge = 1;
        OnShoot?.Invoke();
        OnNewCharge?.Invoke();
        return chargeData;
    }

    public void AddCharge(float addedCharge)
    {
        if (currentCharge >= bulletsData.Last().startingCharge)
            return;
        
        currentCharge += addedCharge;
        currentCharge = Mathf.Clamp(currentCharge, 0, bulletsData.Last().startingCharge);
        Debug.Log(currentCharge);
        OnNewCharge?.Invoke();
    }
}
