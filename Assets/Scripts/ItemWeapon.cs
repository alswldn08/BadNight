using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemWeapon : ItemComponent
{
    [SerializeField] WEAPON type;
    [SerializeField] int ammo;

    protected override void GetItem()
    {
       PlayerManager.i.sc.SetWeapon(type, ammo);
    }
}
