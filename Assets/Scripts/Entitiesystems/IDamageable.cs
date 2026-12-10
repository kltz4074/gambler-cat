using System;
using UnityEngine;

public abstract class IDamageable : MonoBehaviour
{
    public event Action<float, float> OnHealed;
    public event Action<float, float> OnDamaged;
    public event Action OnDeath;
    
    [SerializeField] protected float MaxHealth = 20f;

    protected float currentHealth = 0;
    protected bool isDead = false;

    private void Awake()
    {
        currentHealth = MaxHealth;
        isDead = false;
    }

    public void Heal(float amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0f, MaxHealth);
        OnHealed?.Invoke(currentHealth, amount);
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        OnDamaged?.Invoke(currentHealth, damage);
        TryTriggerDeath();
    }

    private void TryTriggerDeath()
    {
        if (currentHealth > 0f)
            return;
        
        isDead = true;
        OnDeath?.Invoke();
    }
}
