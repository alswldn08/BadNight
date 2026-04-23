using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MineComponent : MonoBehaviour
{
    [SerializeField] GameObject fx;     //ÆøÆÄ ÀÌÆåÆ®

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Enemy"))
        {
            Instantiate(fx,transform.position,default);

            Destroy(gameObject);
        }
    }
}
