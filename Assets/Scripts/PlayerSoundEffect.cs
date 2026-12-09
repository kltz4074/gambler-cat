using UnityEngine;

public class PlayerSoundEffect : MonoBehaviour
{
    private float detectRange;
    public LayerMask monsterLayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        detectRange = GetComponent<AudioSource>().minDistance;

        Collider[] colliders = Physics.OverlapSphere(transform.position, detectRange, monsterLayer);

        if(colliders.Length > 0)
        {
            foreach(Collider collider in colliders)
            {
                collider.GetComponent<Monster>().enableAttack = true;
            }
        }
    }


}
