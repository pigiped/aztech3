using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadBodyBehaviour : MonoBehaviour
{
    [SerializeField] float backTorque;
    [SerializeField] float upForce;
    [SerializeField] float backForce;
    void Start()
    {
        var rb = GetComponent<Rigidbody>();
        rb.AddTorque(Vector3.back * backForce);
        rb.AddForce(Vector3.up * upForce);
        rb.AddForce(Vector3.right * backForce);
    }
}
