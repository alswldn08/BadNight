using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerComponent : MonoBehaviour
{
    int hp;                         //현재 생명력
    [SerializeField] int maxHp;     //최대 생명력
    Animator anit;

    bool isShield = false;          //실드 상태

    // Start is called before the first frame update
    void Start()
    {
        anit = GetComponent<Animator>();
        hp = maxHp;

        UIManager.i.SetHp(hp,maxHp);
    }

    public void TakeDamage(int dmg)
    {
        if (PlayerManager.i.isDead || isShield) return;

        hp -= dmg;
        UIManager.i.SetHp(hp);

        if (hp <= 0) Death();
    }

    void Death()
    {
        PlayerManager.i.SetDeath();
        anit.SetTrigger("Death");
    }

    public void SetShield(bool on)
    {
        if(isShield)
        {          
            //기존의 실드 삭제
            Destroy(GetComponentInChildren<ShieldComponent>().gameObject);
        }

        isShield = on;
    }

}
