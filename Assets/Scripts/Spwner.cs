using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Events;

public class Spwner : MonoBehaviour
{
    Transform target;
    public ObjectPool<GameObject> _pool;

    public GameObject _ball;
    public int _spawnAmount;

    private UnityAction<GameObject> action;


    // Start is called before the first frame update
    void Start()
    {

        target = GameObject.FindGameObjectWithTag("Player").transform;


        _pool = new ObjectPool<GameObject>(() =>
        {
            return Instantiate(_ball);
        }, 
        ball =>
        {
            ball.gameObject.SetActive(true);
            ball.tag = "Alive";
            Vector3 shootDir = (target.transform.position - transform.position).normalized;
            ball.GetComponent<Bullet>().Setup(shootDir);
        }, 
        ball =>
        {
            ball.gameObject.SetActive(false);
        }, 
        ball =>
        {
            Destroy(ball.gameObject);
        }, false, 10, 20);  //ocho al false in caso di problemi metti true


        InvokeRepeating(nameof(Spawn), 0.5f, 0.5f);
    }

    private void Spawn()
    {
        for (var i = 0; i < _spawnAmount; i++)
        {
            var ball = _pool.Get();
            if (ball.transform.CompareTag("Dead"))
            {
                _pool.Release(ball);
            }
        }
    }
    public void Init()
    {
        
    }

}
