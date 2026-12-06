using UnityEngine;

[CreateAssetMenu(fileName = "GunItemsData", menuName = "ScriptableObject/Item/GunData")]
public class GunItemData : ScriptableObject
{
    [field: SerializeField] public float startingCharge { get; private set; } = 0;
    [field: SerializeField] public int maxEnemyHit { get; private set; } = 1;
    [field: SerializeField] public bool canDestoyObjects { get; private set; } = false;
    [field: SerializeField] public float range { get; private set; } = 10000f;
}
