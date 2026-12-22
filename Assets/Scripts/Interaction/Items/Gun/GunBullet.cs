using System;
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
    private EPropsInteractionType propsType = EPropsInteractionType.None;
    private ForceMode forceMode = ForceMode.Impulse;
    private float forceApplied = 0;
    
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

    public void InitializeBullet(ChargedBulletData bulletData)
    {
        damage = bulletData.damage;
        speed = bulletData.speed;
        collider.radius *= bulletData.projectileRadiusMultiplier;
        
        isPiercing = bulletData.isPiercing;
        canDestroyWalls = bulletData.canDestroyWalls;
        propsType = bulletData.propsInteractionType;
        forceMode = bulletData.ForceMode;
        forceApplied = bulletData.forceApplied;
        
        isFading = false;
        
        rb.linearVelocity = transform.forward * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Hit: {other.name}, Layer: {LayerMask.LayerToName(other.gameObject.layer)}");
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
            other.GetComponentInParent<HealthManager>()?.TakeDamage(damage);
            if (!isPiercing) 
                StopBullet();
            
            return;
        }

        // Prop
        if ((propsMask.value & otherLayer) != 0)
        {
            switch (propsType)
            {
                case EPropsInteractionType.None:
                    break;
                case EPropsInteractionType.Knock:
                    ApplyForceToBullet(other);
                    break;
                case EPropsInteractionType.Destroy:
                    Destroy(other.gameObject);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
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

    private void ApplyForceToBullet(Collider otherCollider)
    {
        Rigidbody otherRb = otherCollider.GetComponent<Rigidbody>();
        
        Vector3 forceDir = rb.linearVelocity.normalized;
        Vector3 hitPoint = otherCollider.ClosestPoint(rb.position);
        
        otherRb.AddForceAtPosition(forceDir * forceApplied, hitPoint, forceMode);
    }
}
