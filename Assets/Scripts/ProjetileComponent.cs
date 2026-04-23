using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjetileComponent : MonoBehaviour
{
    Rigidbody rb;

    [SerializeField] float speed = 10;
    [SerializeField] float dTime = 3;
    [SerializeField] GameObject fx;         //ÆøÆÄ ÀÌÆåÆ®    

    private void OnEnable()
    {
        rb = GetComponent<Rigidbody>();
        Destroy(gameObject,dTime);
    }

    public void Move(Vector3 dir)
    {
        rb.velocity = dir * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Enemy"))
        {
            Instantiate(fx, transform.position, default);
            Destroy(gameObject);
        }
    }


}
