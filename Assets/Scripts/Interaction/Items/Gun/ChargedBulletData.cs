using UnityEngine;

[CreateAssetMenu(fileName = "ChargedBulletData", menuName = "ScriptableObject/Item/ChargedBulletData")]
public class ChargedBulletData : ScriptableObject
{
    [field:SerializeField] public float startingCharge { get; private set; } = 0;
    [field: SerializeField] public float damage { get; private set; } = 1;
    [field:SerializeField] public float projectileRadiusMultiplier { get; private set; } = 0;
    [field:SerializeField] public float impactRadiusMultiplier { get; private set; } = 0;
    
    [field:SerializeField] public bool isPiercing { get; private set; } = false;
    [field:SerializeField] public bool canDestroyWalls { get; private set; } = false;
}
