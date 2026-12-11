using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "GunItemData", menuName = "ScriptableObject/Item/GunItemData")]
public class GunItemData : ScriptableObject
{
    public event Action<float> OnNewRotation;
    public event Action<int> OnNewCharge;
    public event Action OnShoot;
    
    [field:SerializeField] public float FireRate { get; private set; } = 2f;
    [field:SerializeField] public GunBullet bulletPrefab { get; private set; }
    
    [field:SerializeField] public float projectileSpeed { get; private set; } = 0;
    
    [field:SerializeField] public List<ChargedBulletData> bulletsData { get; private set; } = new();
    
    [field:SerializeField] public int rotationsToGenerateOnCharge { get; private set; } = 6;
    [field:SerializeField] public int maxChargeBullet { get; private set; } = 6;
    [field:SerializeField] public float chargeRate { get; private set; } = 1f;
    
    private int currentCharge = 1;
    private float currentRotationCount = 0;
    

    public void Initialize()
    {
        OnNewCharge?.Invoke(currentCharge = 1);
        OnNewRotation?.Invoke(currentRotationCount = 0);
    }
    
    public ChargedBulletData Shoot()
    {
        ChargedBulletData chargeData = bulletsData.LastOrDefault(x => x.startingCharge <= currentCharge);
        OnShoot?.Invoke();
        OnNewCharge?.Invoke(currentCharge = 1);
        return chargeData;
    }

    public void AddCharge(float addedCharge)
    {
        if (currentCharge >= maxChargeBullet)
            return;
        
        currentRotationCount += addedCharge;
        OnNewRotation?.Invoke(currentRotationCount);

        if (currentRotationCount >= rotationsToGenerateOnCharge)
        {
            OnNewCharge?.Invoke(currentCharge = Mathf.Clamp(currentCharge + 1, 0, maxChargeBullet));
            OnNewRotation?.Invoke(currentRotationCount = 0);
        }
    }
}
