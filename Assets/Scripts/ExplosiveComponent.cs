using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosiveComponent : MonoBehaviour
{
    [SerializeField] int dmg = 50;
    [SerializeField] float dTime = 1;
    SphereCollider sphereCol;

    private void Start()
    {
        sphereCol = GetComponent<SphereCollider>();
        Destroy(gameObject, dTime);

        Invoke("SetCollider", 0.1f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyComponent>().TakeDamage(dmg);
        }
    }

    void SetCollider()
    {
        sphereCol.enabled = false;      //충돌 박스 비활성화
    }
}
