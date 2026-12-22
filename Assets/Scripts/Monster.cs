using System.Collections;
using UnityEngine;

public class Monster : MonoBehaviour
{
    [SerializeField] private SpiderMonster spiderMonster = null;
    [SerializeField] private HealthManager healthManager = null;
    [SerializeField] private AudioSource audioSource = null;
    [SerializeField] private AudioClip audioClipDeath = null;

    [Header("Physics")]
    [SerializeField] private float momentumMultiplier = 0.8f;
    [SerializeField] private float deathDamping = 5f;
    
    public bool enableAttack;

    private void Start()
    {
        spiderMonster = GetComponent<SpiderMonster>();
        
        healthManager.OnDeath += HealthManager_OnDeath;
        
        enableAttack = false;
    }

    private void HealthManager_OnDeath()
    {
        if (spiderMonster.isDead)
            return;

        Vector3 deathVelocity = spiderMonster.agent.velocity;

        spiderMonster.isDead = true;
        spiderMonster.canDetect = false;
        enableAttack = false;

        spiderMonster.StopAllCoroutines();

        spiderMonster.agent.enabled = false;

        Rigidbody rb = GetComponent<Rigidbody>();

        rb.isKinematic = false;
        rb.linearDamping = deathDamping ;
        rb.linearVelocity = deathVelocity * momentumMultiplier;

        spiderMonster.animator.SetFloat("moveSpeed", 0f);
        spiderMonster.animator.ResetTrigger("AttackTrigger");
        spiderMonster.animator.SetTrigger("DeathTrigger");

        audioSource.Stop();
        AudioSource.PlayClipAtPoint(audioClipDeath, transform.position, 1f);

        Destroy(gameObject, audioClipDeath.length);
    }
    private void OnDestroy()
    {
        healthManager.OnDeath -= HealthManager_OnDeath;
    }
}
