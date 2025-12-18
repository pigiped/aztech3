using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ShooterAddon : MonoBehaviour
{

    //Shooter variables
    public Transform projectile;
    public Transform mouth;

    private ObjectPool<Transform> _pool;

    private void Start()
    {
        _pool = new ObjectPool<Transform>(() =>
        {
            return Instantiate(projectile);
        }, transform =>
        {
            transform.gameObject.SetActive(true);
        }, transform =>
        {
            transform.gameObject.SetActive(false);
        }, transform =>
        {
            Destroy(transform.gameObject);
        }, false, 10, 20);  //ocho al false in caso di problemi metti true
    }

    //shoots a projectile at given target
    public void Shoot(Transform target)
    {
        
        Transform projectileTransform = Instantiate(projectile, mouth.position, Quaternion.identity);
        //OBJECT POOLING GUARDA VIDEO
        Vector3 shootDir = (target.transform.position - transform.position).normalized;
        projectileTransform.GetComponent<Bullet>().Setup(shootDir); //call to the bullet script
        
        
    }
}
