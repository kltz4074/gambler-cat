using System.Collections;
using UnityEngine;

public class Monster : MonoBehaviour
{
    [SerializeField] private SpiderMonster spiderMonster = null;
    [SerializeField] private HealthManager healthManager = null;
    [SerializeField] private AudioSource audioSource = null;
    [SerializeField] private AudioClip audioClipDeath = null;
    
    public bool enableAttack;

    private void Start()
    {
        spiderMonster = GetComponent<SpiderMonster>();
        
        healthManager.OnDeath += HealthManager_OnDeath;
        
        enableAttack = false;
    }

    private void HealthManager_OnDeath()
    {
        spiderMonster.agent.isStopped = true;
        spiderMonster.agent.nextPosition = transform.position;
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
