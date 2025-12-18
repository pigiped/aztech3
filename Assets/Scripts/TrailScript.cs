using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrailScript : MonoBehaviour
{
    private void Start()
    {
        Invoke("Kys", 0.6f);
    }
    void Update()
    {
        transform.Translate(Vector3.forward * 10);
    }

    void Kys()
    {
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
