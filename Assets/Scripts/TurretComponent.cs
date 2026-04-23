using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurretComponent : MonoBehaviour
{
    GameObject target;
    EnemyComponent ec;

    [SerializeField] Transform head;            //터렛 머리
    [SerializeField] Transform shootPoint;      //미사일 발사 위치
    [SerializeField] GameObject missile;        //미사일 프리팹

    [SerializeField] float dur = 10;            //터렛 지속 시간
    [SerializeField] float atkRate = 0.3f;      //발사 간격
    [SerializeField] float rotSpeed = 10;       //터렛 머리 회전 속도

    IEnumerator shootCor;                       //발사 코루틴 메소드 담아둘 변수


    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject, dur);
    }

    private void OnTriggerStay(Collider other)
    {
        if (target == null)
        {
            if (other.CompareTag("Enemy"))
            {
                target = other.gameObject;
                ec = other.GetComponent<EnemyComponent>();

                shootCor = Shoot();
                StartCoroutine(shootCor);
            }          
        }
        else
        {
            if(ec.IsDead)
            {
                target = null;      //타겟 에너미를 비워줌
                StopCoroutine(shootCor);
            }
        }         
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject == target)
        {
            target = null;
            StopCoroutine(shootCor);
        }
    }


    private void Update()
    {
        RotateHead();
    }

    void RotateHead()
    {
        if (target == null) return;

        //방향 벡터
        Vector3 dir = target.transform.position - transform.position;
        Quaternion rot = Quaternion.LookRotation(dir);

        head.rotation = Quaternion.Slerp(head.rotation, rot, Time.deltaTime * rotSpeed);
    }

    IEnumerator Shoot()
    {
        yield return new WaitForSeconds(0.5f);

        while(target)
        {
            yield return new WaitForSeconds(atkRate);
                     
            //미사일 생성
            GameObject proj = Instantiate(missile, shootPoint.position, shootPoint.rotation);

            //슛 포인트의 전방으로 발사
            proj.GetComponent<ProjetileComponent>().Move(shootPoint.forward);
        }
    }

}
