using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemActive : ItemComponent
{
    [SerializeField] ACTIVE_ITEM type;

    protected override void GetItem()
    {
        PlayerManager.i.isc.SetItem(type);
    }
}
