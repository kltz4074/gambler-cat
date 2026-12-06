using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GunItem : ItemBase
{
    [Space]
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private LayerMask destroyableObjectMask;
    [SerializeField] public List<GunItemData> gunDatas = new();

    [HideInInspector] public float currentCharge = 0;

    public override void OnActivated() // on Left mouse button pressed  (fire)
    {
        base.OnActivated();
        Shoot();
        PostShoot();
    }

    public override void OnItemUpdate()
    {
        GetComponent<Renderer>().material.color = Color.Lerp(Color.red, Color.blue, Mathf.PingPong(Time.time, 1));
    }

    private void Shoot()
    {
        GunItemData gunData = 
            gunDatas.LastOrDefault(x => x.startingCharge <= currentCharge);

        bool isMultipleHit = gunData.maxEnemyHit > 1;
        LayerMask hittingObjectsMask = enemyMask | (gunData.canDestoyObjects ? destroyableObjectMask : 0);

        List<RaycastHit> hits = null;
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (isMultipleHit)
            hits = Physics.RaycastAll(ray, gunData.range, hittingObjectsMask).ToList();
        else
        {
            bool hit = Physics.Raycast(ray, out RaycastHit hitInfo, gunData.range, hittingObjectsMask);
            hits = hit ? new List<RaycastHit> { hitInfo } : null;
        }


        if (hits == null || hits.Count == 0)
            return;

        int count = 0;
        foreach (RaycastHit hitInfo in hits)
        {
            if (count >= gunData.maxEnemyHit)
                break;

            if (GamblersUtility.IsInMask(enemyMask, hitInfo.collider.gameObject.layer))
            {
                //Replace with apply damage
                Destroy(hitInfo.collider.gameObject);
                ++count;
            }
            
            if (GamblersUtility.IsInMask(destroyableObjectMask, hitInfo.collider.gameObject.layer))
                Destroy(hitInfo.collider.gameObject);   
        }
    }

    private void PostShoot()
    {
        currentCharge = 0;
    }
}