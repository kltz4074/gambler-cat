using System.Collections;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class SpiderMonster : MonoBehaviour
{
    public Monster monsterScript;
    public NavMeshAgent agent;
    public Animator animator;

    public Transform[] movePoints;
    private int currentMovePoint;
    int pointAddAmount = 1;

    public LayerMask wallLayer;

    public Camera monsterCamera;

    [SerializeField]
    private Transform playerTransform;
    private HealthManager playerHealthManager;

    public bool canDetect;
    private float detectCounter;
    public float detectSpeed;

    private bool isColliding;

    //Stats
    public float moveSpeed;
    public float walkSpeed;
    public float runSpeed;

    private float attackCounter;
    public float attackCooldown;

    public float angularSpeed;
    public bool hasWaitTime;
    public float waitTime;

    public float damage;

    private bool isAttacking;
    public bool hasFollowLimit;
    public float followLimit;
    private float followCounter;

    Coroutine idleCoroutine;
    
    [SerializeField] private AudioSource audioSource = null;
    [SerializeField] private AudioClip audioClipFootStep = null;

    public bool isDead = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        monsterScript = GetComponent<Monster>();
        playerTransform = GameObject.FindWithTag("Player").transform;
        playerHealthManager = playerTransform.GetComponent<HealthManager>();

        //Default values
        isColliding = false;
        isAttacking = false;
        attackCounter = attackCooldown;
        followCounter = 0.0f;
        currentMovePoint = 0;
        detectCounter = 0.0f;

        agent.speed = moveSpeed;
        agent.angularSpeed = angularSpeed;
        
        audioSource.clip = audioClipFootStep;
        audioSource.loop = true;
    }

    private void Update()
    {
        if (isDead)
            return;
        
        //Attack on sound
        if (monsterScript.enableAttack)
        {
            monsterScript.enableAttack = false;
            //Move to player
            agent.isStopped = false;
            agent.SetDestination(playerTransform.position);

        }

        //If can detect
        if (canDetect)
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
                    Debug.Log("Spider sees the player!");

                    //If idle coroutine is running, stop it
                    if (idleCoroutine != null)
                    {
                        Debug.Log("Spider Idle Coroutine Stoped");
                        StopCoroutine(idleCoroutine);
                        idleCoroutine = null;
                    }

                    Debug.Log("Moving towards the player!");
                    //Move to player
                    agent.isStopped = false;
                    agent.SetDestination(playerTransform.position);


                    if (moveSpeed != runSpeed)
                    {
                        //Update speed in this script
                        moveSpeed = runSpeed;
                        //Enable running animation
                        animator.SetFloat("moveSpeed", 1.0f);
                        //Update agent speed
                        agent.speed = moveSpeed;
                    }

                    //If monster has a follow time limit
                    if (hasFollowLimit && !isAttacking)
                    {
                        //Count time
                        followCounter += Time.deltaTime;

                        //If it's time to stop following
                        if(followCounter > followLimit)
                        {
                            Debug.Log("Spider Monster Goes Back To Patrol");
                            //Reset the counter
                            followCounter = 0.0f;

                            //Move to the current point from positions array
                            agent.SetDestination(movePoints[0].position);

                            //Monster can not detect
                            canDetect = false;

                            //If idle coroutine is NOT running, start it
                            if (idleCoroutine == null)
                                idleCoroutine = StartCoroutine(Idle());
                        }
                    }


                }
                //If player is not visible and monster is not moving
                else if (agent.velocity.magnitude < 0.1f)
                {
                    Debug.Log("Spider Monster Doesn'T See Player");
                    //If idle coroutine is NOT running, start it
                    if (idleCoroutine == null)
                        idleCoroutine = StartCoroutine(Idle());
                }

            }
        }
        
        HandleFootStepsAudio();
    }

    //On collision without physics
    private void OnTriggerEnter(Collider other)
    {
        if (isDead)
            return;
        
        //If collider is player
        if (other.CompareTag("Player"))
        {
            Debug.Log("Spider Monster Enters Player");

            //Stop idle coroutine if it is running
            if (idleCoroutine != null)
                StopCoroutine(idleCoroutine);

            //Stop detecting player
            canDetect = false;

            //Now monster is attacking
            isAttacking = true;

            //Stop nav agent from moving
            agent.isStopped = true;

            //Move speed 0 (monster is stationary)
            moveSpeed = 0;

            //Update nav agent speed
            agent.speed = moveSpeed;

            //Enable idle animation
            animator.SetFloat("moveSpeed", 0.0f);
        }
    }

    //While collision without physics
    private void OnTriggerStay(Collider other)
    {
        if (isDead)
            return;
        
        //If collider is player
        if (other.CompareTag("Player"))
        {
            //Monster is now colliding
            if (!isColliding)
                isColliding = true;

            Debug.Log("Spider Monster Stays In Player");

            //Attack logic
            attackCounter += Time.deltaTime;
            if(attackCounter > attackCooldown)
            {
                //Rotate monster towards player
                Vector3 lookAtPosition = new Vector3(other.transform.position.x, transform.position.y, other.transform.position.z);
                transform.LookAt(lookAtPosition);

                Debug.Log("Spider Attacks Player");

                //Reset counter
                attackCounter = 0.0f;

                //Enable attack animation
                animator.SetTrigger("AttackTrigger");
            }
        }
    }

    //On exiting collider without phyisics
    private void OnTriggerExit(Collider other)
    {
        if (isDead)
            return;
        
        //If collider is player
        if (other.CompareTag("Player"))
        {
            Debug.Log("Spider Monster Exits Player");

            //Start detecting
            canDetect = true;

            //Monster is NOT attacking now
            isAttacking = false;

            //Enable nav agent movement
            agent.isStopped = false;

            //Monster is not colliding anymore
            isColliding = false;
        }
    }

    IEnumerator Idle()
    {
        if (isAttacking)
            isAttacking = false;

        Debug.Log("Spider Idle Coroutine Started");

        float waitCounter = 0.0f;

        agent.isStopped = false;
        //Update move speed in this script
        moveSpeed = walkSpeed;
        //Update agent speed
        agent.speed = moveSpeed;
        //Enable walking animation
        animator.SetFloat("moveSpeed", 0.5f);

        //Start moving to current point
        agent.SetDestination(movePoints[currentMovePoint].position);

        while (true)
        {
            //If we reached a point
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                Debug.Log("Spider Switches Points");

                canDetect = true;

                currentMovePoint += pointAddAmount;

                if(currentMovePoint == movePoints.Length - 1)
                {
                    pointAddAmount = -1;
                }

                if(currentMovePoint == 0)
                {
                    pointAddAmount = 1;
                }

                Debug.Log("Spider moves to point " + currentMovePoint.ToString());
                //Start moving to current point
                agent.SetDestination(movePoints[currentMovePoint].position);

            }

            //Stop moving logic
            if (hasWaitTime)
            {
                waitCounter += Time.deltaTime;
                if (waitCounter > waitTime)
                {
                    waitCounter = 0.0f;

                    //Stop moving
                    agent.isStopped = true;
                    //Enable idle animation
                    animator.SetFloat("moveSpeed", 0f);

                    //Wait some time
                    yield return new WaitForSeconds(2.0f);

                    //Start moving
                    agent.isStopped = false;
                    //Enable walking animation
                    animator.SetFloat("moveSpeed", 0.5f);

                }
            }
          
            //Wait 1 frame
            yield return null;
        }
    }



    private bool PlayerIsVisible()
    {   
        if (isColliding)
            return true;

        //If player does exist
        if (playerTransform != null)
        {
            Plane[] planes = GeometryUtility.CalculateFrustumPlanes(monsterCamera);

            bool isInCameraView = planes.All(plane => plane.GetDistanceToPoint(playerTransform.position) >= 0);

            bool isWallInBetween = false;

            //Calculate raycast distance
            float raycastDistance = (transform.position - playerTransform.position).magnitude;

            //Calculate raycast direction
            Vector3 raycastDirection = (playerTransform.position - transform.position).normalized;

            //Raycast at walls
            if (Physics.Raycast(transform.position, raycastDirection, out RaycastHit hit, raycastDistance, wallLayer))
            {
                isWallInBetween = true;
            }

            //If player is in view and there is no wall
            if(isInCameraView && !isWallInBetween)
            {
                return true;
            }
            //If player is not in view or there is a wall
            else
            {
                return false;
            }
        }
        //If player doesn't exist
        else
        {
            return false;
        }
        
    }

    public void DealDamageToPlayer()
    {
        playerHealthManager.TakeDamage(damage);
    }
    
    private void HandleFootStepsAudio()
    {
        bool isMoving = !agent.isStopped && agent.velocity.magnitude > 0.1f;

        if (isMoving)
        {
            audioSource.pitch = (Mathf.Approximately(moveSpeed, runSpeed)) ? 1.3f : 1.0f;

            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else
        {
            if (audioSource.isPlaying)
                audioSource.Stop();
        }
    }
}
