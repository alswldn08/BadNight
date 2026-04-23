using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum WEAPON
{
    NORMAL,
    FLAME,
    SHOTGUN,
    E_LASER
}


public abstract class WeaponComponent : MonoBehaviour
{
    [SerializeField] protected int dmg;
    [SerializeField] protected float rate;
    [SerializeField] protected float cri;
    [SerializeField] protected float stateChance;

    [SerializeField] protected WEAPON wtype;
    protected bool canShoot = true;

    int ammo = 0;                                   //남은 발수
    protected bool isAuto = false;                  //자동발사 여부

    [SerializeField] int addDmg = 2;                //레벨 당 추가 데미지
    [SerializeField] float reduceRate = 10;         //레벨 당 발사 대기 시간 감소치
    float reduceRateValue = 0;                      //rate에 적용할 실제 감소치

    public abstract void Shoot(bool on = false);

    protected IEnumerator Rate()
    {
        canShoot = false;
        yield return new WaitForSeconds(rate);
        canShoot = true;
    }

    float SetCalculateRate()
    {
        int temp = PlayerManager.i.abLv[(int)ABILITY.ASPD] -1;
        float reduceRateValue = rate;
        float reduceTemp = 0;
        for(int i = 0; i < temp; i++)
        {
            reduceRateValue /= reduceRate;
        }

        return reduceRateValue;
    }

    public void SetAmmo(int val) { ammo = val; }
    protected void ReduceAmmo()
    {
        ammo--;     //총알 감소
        UIManager.i.SetWeaponUI(wtype, ammo);

        if (ammo == 0)
        {
            //기본 무기로 변경
            PlayerManager.i.sc.SetWeapon();
        }
    }

    protected void AttackEenemy(GameObject ene)
    {
        int dmgTemp = (PlayerManager.i.abLv[(int)ABILITY.ATK] - 1) * addDmg;        //레벨에 따른 추가 데미지 계산

        ene.GetComponent<EnemyComponent>().TakeDamage(dmg + dmgTemp);
    }
}
