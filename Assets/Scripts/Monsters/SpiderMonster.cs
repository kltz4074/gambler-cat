using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class SpiderMonster : MonoBehaviour
{
    public NavMeshAgent agent;

    public Transform[] movePoints;
    private int currentMovePoint;

    public Camera monsterCamera;

    [SerializeField]
    private Transform playerTransform;

    private float detectCounter;
    public float detectSpeed;

    //Stats
    private bool isAttacking;
    public float moveSpeed;
    public float waitTime;

    Coroutine idleCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Default values
        currentMovePoint = 0;
        detectCounter = 0.0f;
        isAttacking = false;

        agent.speed = moveSpeed;
    }

    private void Update()
    {
        //Count time in seconds
        detectCounter += Time.deltaTime;

        //If its time to detect
        if (detectCounter > detectSpeed)
        {
            //Reset counter
            detectCounter = 0.0f;

            //If player is visible
            if (PlayerIsVisible())
            {
                Debug.Log("spider sees the player!");

                //If idle coroutine is running, stop it
                if (idleCoroutine != null)
                {
                    Debug.Log("Spider Idle Coroutine Stoped");
                    StopCoroutine(idleCoroutine);
                    idleCoroutine = null;
                }

                Debug.Log("moving towards the player!"); 
                //Move to player
                agent.isStopped = false;
                agent.SetDestination(playerTransform.position);
                isAttacking = true;

                
            }
            //If player is not visible and monster is not moving
            else if (agent.velocity.magnitude < 0.1f)
            {
                //Stop moving
                isAttacking = false;

                //If idle coroutine is NOT running, start it
                if (idleCoroutine == null)
                    idleCoroutine = StartCoroutine(Idle());
            }

        }

    }

    IEnumerator Idle()
    {
        Debug.Log("Spider Idle Coroutine Started");

        float waitCounter = 0.0f;

        //Start moving to current point
        agent.SetDestination(movePoints[currentMovePoint].position);

        int pointAddAmount = 1;

        while (true)
        {
            //If we reached a point
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                Debug.Log("Spider Switches Points");

                currentMovePoint += pointAddAmount;

                if(currentMovePoint == movePoints.Length - 1)
                {
                    pointAddAmount = -1;
                }

                if(currentMovePoint == 0)
                {
                    pointAddAmount = 1;
                }    

                //Start moving to current point
                agent.SetDestination(movePoints[currentMovePoint].position);

            }

            //Stop moving logic
            waitCounter += Time.deltaTime;
            if(waitCounter > waitTime)
            {
                waitCounter = 0.0f;

                //Stop moving
                agent.isStopped = true;

                //Wait some time
                yield return new WaitForSeconds(2.0f);

                //Start moving
                agent.isStopped = false;
            }


            //Wait 1 frame
            yield return null;
        }
    }



    private bool PlayerIsVisible()
    {
        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(monsterCamera);
        return planes.All(plane => plane.GetDistanceToPoint(playerTransform.position) >= 0);
    }
}
