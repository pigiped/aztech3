using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class FlyingTarget : MonoBehaviour
{
    public float health = 50f;
    public float baseOffset;
    
    NavMeshAgent agent;
    Rigidbody rb;
    [SerializeField] GameObject DeadPrefab;


    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
    }

    public void TakeDamage(float amount)
    {
        health -= amount;
        if (health <= 0f)
        {
            ExchangeModel();
            Destroy(gameObject);
        }
    }

    private void ExchangeModel()
    {
        Instantiate(DeadPrefab, transform.position, transform.rotation);
    }
}
