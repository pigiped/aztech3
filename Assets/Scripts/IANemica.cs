using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class IANemica : MonoBehaviour
{

    NavMeshAgent agent;
    Transform target;
    Animator animator;
    ShooterAddon shooterAddon;

    float pathUpdateDelay = 0.2f;
    float pathUpdateDeadline;
    float timeBetweenAttacks = 1f;

    float attackDistanceOffset = 1f;

    bool alreadyAttacked;

    void Awake()
    {
        //get all the variables
        agent = GetComponent<NavMeshAgent>();
        target = GameObject.FindGameObjectWithTag("Player").transform;
        animator = GetComponent<Animator>();
        shooterAddon = GetComponent<ShooterAddon>();
    }


    void Update()
    {
        //send the enemy to the target
        LookAtTarget();
        PathUpdate();

        //if the target is in range attack and if the enemy is a shooter calls the shooterAddon script
        if((target.position - this.transform.position).magnitude <= agent.stoppingDistance + attackDistanceOffset)
        {
            animator.SetBool("isAttacking",true);
            if(shooterAddon != null && !alreadyAttacked)
            {
                shooterAddon.Shoot(target);
                alreadyAttacked = true;
                Invoke(nameof(ResetAttack), timeBetweenAttacks);
            }
        }
        else
        {
            animator.SetBool("isAttacking", false);
        }
        
        //set the walking animation
        animator.SetFloat("speed", agent.desiredVelocity.magnitude);
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    //make the enemy look at the target
    private void LookAtTarget()
    {
        Vector3 lookPos = target.position - this.transform.position;
        lookPos.y = 0;
        Quaternion rotation = Quaternion.LookRotation(lookPos);
        transform.rotation = Quaternion.Lerp(transform.rotation, rotation, 0.2f);
    }

    private void PathUpdate()
    {
        if (agent.enabled)
        {
            if (Time.time >= pathUpdateDeadline && agent != null)
            {
                pathUpdateDeadline = Time.time + pathUpdateDelay;
                agent.SetDestination(target.position);
            }
        }
    }

    
}
