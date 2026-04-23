using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponFlame : WeaponComponent
{
    ParticleSystem fx;
    IEnumerator flameCor;

    BoxCollider col;

    private void Start()
    {
        fx = GetComponentInChildren<ParticleSystem>();
        col = GetComponent<BoxCollider>();  
    }

    public override void Shoot(bool on = false)
    {      
        isAuto = on;

        if(on)
        {
            if (flameCor != null) StopCoroutine(flameCor);

            flameCor = StartFlame();
            StartCoroutine(flameCor);
        }     
    }


    IEnumerator StartFlame()
    {
        while(isAuto)
        {
            if(!fx.isPlaying)
            {
                fx.Play();      //이펙트 실행
            }
            else
            {
                ReduceAmmo();   //총알 감소
                col.enabled = true;     //충돌 박스 활성화
            }

            yield return new WaitForSeconds(rate);  //간격만큼 대기
            col.enabled = false;
        }

        fx.Stop();              //이펙트 중지
    }

    private void OnParticleCollision(GameObject other)
    {
        if(other.CompareTag("Enemy"))
        {
            AttackEenemy(other);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            AttackEenemy(other.gameObject);
        }
    }
}
