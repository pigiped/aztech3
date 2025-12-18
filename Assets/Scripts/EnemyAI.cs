using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public NavMeshAgent agent;

    public Transform player;

    public LayerMask groundMask, playerMask;

    public Animator animator;

    //Shooter variables
    public bool isAShooter;
    public Transform projectile;
    public Transform mouth;

    //Patroling
    public Vector3 walkPoint;
    bool walkPointSet;
    public float walkPointRange;

    //Attacking
    public float timeBetweenAttacks;
    bool alreadyAttacked;
    bool isAttacking = false;

    //States
    public float sightRange, attackRange;
    public bool playerInSightRange, playerInAttackRange;

    private void Awake()
    {
        player = GameObject.Find("FirstPersonPlayer").transform;
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        //Check for sight and attack range
        //da cambiare il sight range in true fisso se entra in check sphere una volta poi parte un timer di tot secondi e rifa il controllo quindi durante il timer lo insegue sempre anche se fuori check sphere
        //non e vero si fa che triggera quando entra in livello
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, playerMask);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, playerMask);



        //if (!playerInSightRange && !playerInAttackRange) Patroling();
        if (playerInSightRange && !playerInAttackRange)
        {
            ChasePlayer();
            //isAttacking = false;
        }
        if (playerInSightRange && playerInAttackRange)
        {
            AttackPlayer();
            //isAttacking = true;
        }
        //animate
        animator.SetFloat("speed", agent.desiredVelocity.sqrMagnitude);
        //animator.SetBool("isAttacking", isAttacking);
    }

    /*
    private void Patroling()
    {
        if (!walkPointSet) SearchWalkPoint();

        if (walkPointSet)
        {
            agent.SetDestination(walkPoint);
        }

        Vector3 distanceToWalkpoint = transform.position - walkPoint;

        //Walkpoint reached
        if(distanceToWalkpoint.magnitude < 1f)
        {
            walkPointSet = false;
        }
    }
    

    private void SearchWalkPoint()
    {
        //Calculate random point in range
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        if (Physics.Raycast(walkPoint, -transform.up, 2f, groundMask))
        {
            walkPointSet = true;
        }
            
    }
    */

    private void ChasePlayer()
    {
        agent.isStopped = false;
        transform.LookAt(player);
        agent.SetDestination(player.position);
    }

    private void AttackPlayer()
    {
        //Make sure enemy doesnt move
        //agent.SetDestination(transform.position);
        agent.isStopped = true;

        //transform.LookAt(player);

        if (!alreadyAttacked)
        {
            if (isAShooter)
            {
                Transform projectileTransform = Instantiate(projectile,mouth.position,Quaternion.identity);

                Vector3 shootDir = (player.transform.position - transform.position).normalized;
                projectileTransform.GetComponent<Bullet>().Setup(shootDir);
            }

            Debug.Log("attacking the player");

            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(walkPoint, 1);
    }

}
