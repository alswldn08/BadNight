using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponNormal : WeaponComponent
{
    [SerializeField] float range = 30;  //무기 사거리

    Ray ray;
    RaycastHit hit;
    int enemyMask;

    LineRenderer lineRen;

    // Start is called before the first frame update
    void Start()
    {
        enemyMask = LayerMask.GetMask("Enemy");
        lineRen = GetComponent<LineRenderer>();
    }
        

    public override void Shoot(bool on = false)
    {
        if (!canShoot) return;

        ray.origin = transform.position;        //레이 시작 지점
        ray.direction = transform.forward;      //레이 진행 방향

        lineRen.SetPosition(0, ray.origin);     //라인 렌더러 시작 포지션 셋팅
        lineRen.startWidth = 0.1f;

        if (Physics.Raycast(ray,out hit, range, enemyMask))
        {            
            //데미지 처리
            lineRen.SetPosition(1, hit.point);  //라인 렌더러 끝 지점 셋팅

            AttackEenemy(hit.collider.gameObject);
        }
        else lineRen.SetPosition(1, ray.origin + ray.direction * range);
        //라인 렌더러 끝 지점 셋팅

        StartCoroutine(Rate());
        StartCoroutine(SetLine());
    }

    IEnumerator SetLine()
    {
        float w = lineRen.startWidth;
        float t = 0;

        while(true)
        {
            lineRen.startWidth = Mathf.Lerp(w, 0, t += 3 * Time.deltaTime);

            if (lineRen.startWidth <= 0) break;

            yield return new WaitForEndOfFrame();
        }
    }
}
