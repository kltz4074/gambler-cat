using System;
using UnityEngine;

public class HealthManager : MonoBehaviour
{
    public event Action<float, float> OnHealed;
    public event Action<float, float> OnDamaged;
    public event Action OnDeath;

    [SerializeField] private float MaxHealth = 20f;

    private float currentHealth = 0;
    private bool isDead = false;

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
        if (isDead || damage <= 0f)
            return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);

        OnDamaged?.Invoke(currentHealth, damage);

        TryTriggerDeath();
    }

    private void TryTriggerDeath()
    {
        if (isDead || currentHealth > 0f)
            return;

        isDead = true;
        OnDeath?.Invoke();
    }
}