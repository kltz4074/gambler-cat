using UnityEngine;

public class Monster : MonoBehaviour
{
    [SerializeField] private HealthManager healthManager;
    
    public bool enableAttack;

    private void Start()
    {
        healthManager.OnDeath += HealthManager_OnDeath;
        
        enableAttack = false;
    }

    private void HealthManager_OnDeath()
    {
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        healthManager.OnDeath -= HealthManager_OnDeath;
    }
}
