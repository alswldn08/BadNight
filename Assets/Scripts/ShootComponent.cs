using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootComponent : MonoBehaviour
{
    [SerializeField] GameObject[] weapons;      //무기 프리팹 담아둘 배열
    [SerializeField] WEAPON wType;              //현재 무기의 타입
    GameObject curretWeaponObj;                 //현재 무기 오브젝트
    WeaponComponent wc;                         //현재 무기의 WeaponComponent

    Transform gunEnd;                           //총구 끝

    // Start is called before the first frame update
    void Start()
    {
        gunEnd = transform.GetChild(1);
        SetWeapon();
    }

    private void Update()
    {
        if (PlayerManager.i.isDead) return;

        if (wType == WEAPON.NORMAL || wType == WEAPON.SHOTGUN)
        {
            if (Input.GetMouseButtonDown(0)) wc.Shoot();
        }
        else
        {
            if (Input.GetMouseButtonDown(0)) wc.Shoot(true);
            else if(Input.GetMouseButtonUp(0)) wc.Shoot();
        }
     
    }

    public void SetWeapon(WEAPON _t = WEAPON.NORMAL, int _ammo = 0)
    {
        wType = _t;         //무기 타입 변경
        
        if(curretWeaponObj != null) Destroy(curretWeaponObj);   //현재 무기 삭제

        //새로운 무기 생성
        curretWeaponObj = Instantiate(weapons[(int)_t], gunEnd.position, gunEnd.rotation, gunEnd);
        wc = curretWeaponObj.GetComponent<WeaponComponent>();
        wc.SetAmmo(_ammo);

        UIManager.i.SetWeaponUI(_t, _ammo, true);

    }
}
