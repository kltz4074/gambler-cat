using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunBullet : MonoBehaviour
{
    [Header("Fade")]
    [SerializeField] private float fadeTime = 1f; 
    
    [Header("Collision")]
    [SerializeField] private float baseRadius = 0.1f;
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private LayerMask propsMask;
    [SerializeField] private LayerMask wallsMask;
    [SerializeField] private string spentBulletLayerName;

    private float damage = 0;
    
    //Movement
    private float speed = 0;
    private float radius = 0;
    
    //Behaviour
    private bool isPiercing = false;
    private bool canDestroyWalls = false;
    
    private bool isFading = false;

    private SphereCollider collider = null;
    private Rigidbody rb = null;
    
    private List<GameObject> hitEnemies = new();

    private void Awake()
    {
        collider = GetComponent<SphereCollider>();
        collider.isTrigger = true;
        
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        
        gameObject.transform.localScale = Vector3.one * baseRadius;
    }

    public void InitializeBullet(ChargedBulletData bulletData, float bulletSpeed)
    {
        damage = bulletData.damage;
        speed = bulletSpeed;
        collider.radius *= bulletData.projectileRadiusMultiplier;
        isPiercing = bulletData.isPiercing;
        canDestroyWalls = bulletData.canDestroyWalls;
        isFading = false;
        
        rb.linearVelocity = transform.forward * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isFading) 
            return;

        int otherLayer = 1 << other.gameObject.layer;

        //Wall & ground
        if ((1 & otherLayer) != 0 || (wallsMask.value & otherLayer) != 0)
        {
            if ((wallsMask.value & otherLayer) != 0 && canDestroyWalls)
                Destroy(other.gameObject); //Maybe implement interface instead of layermask
            
            StopBullet();
            return;
        }

        // Enemy
        if ((enemyMask.value & otherLayer) != 0 && !hitEnemies.Contains(other.gameObject))
        {
            hitEnemies.Add(other.gameObject);
            other.GetComponent<HealthManager>()?.TakeDamage(damage);
            if (!isPiercing) 
                StopBullet();
            
            return;
        }

        // Prop
        if ((propsMask.value & otherLayer) != 0)
        {
            if (isPiercing)
            {
                Destroy(other.gameObject);
                return;
            }

            StopBullet();
        }
    }
    
    private void StopBullet()
    {
        isFading = true;

        gameObject.layer = LayerMask.NameToLayer(spentBulletLayerName);
        
        collider.isTrigger = false;
        
        rb.useGravity = true;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        StartCoroutine(Fade());
    }

    private IEnumerator Fade()
    {
        Vector3 start = transform.localScale;
        for (float t = 0f; t < fadeTime; t += Time.deltaTime)
        {
            transform.localScale = Vector3.Lerp(start, Vector3.zero, t / fadeTime);
            yield return null;
        }
        Destroy(gameObject);
    }
}
