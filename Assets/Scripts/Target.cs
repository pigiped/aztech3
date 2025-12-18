using UnityEngine;
using UnityEngine.AI;

public class Target : MonoBehaviour
{
    public float health = 50f;
    Animator animator;
    NavMeshAgent agent;
    public float baseOffset;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
    }

    public void TakeDamage(float amount)
    {
        health -= amount;
        if(health <= 0f)
        {
            //faccio parti l'animazione
            if (animator != null)
            {
                animator.SetBool("isDead", true);
            }
        }
    }

    public void AgentDisactivate()
    {
        agent.baseOffset = baseOffset;
        agent.isStopped = true;
    }

    void Die()
    {
        Destroy(gameObject);
    }


    
}
