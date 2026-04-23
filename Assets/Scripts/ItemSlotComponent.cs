using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ItemSlotComponent : MonoBehaviour
{
    //아이템 슬롯 배열
    [SerializeField] ACTIVE_ITEM[] slots = new ACTIVE_ITEM[3];

    [SerializeField] GameObject[] items;        //아이템 사용 시 생성될 프리팹 오브젝트 배열

   
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("1")) UseItem(0);
        else if(Input.GetKeyDown("2")) UseItem(1);
        else if(Input.GetKeyDown("3")) UseItem(2);
    }

    public void SetItem(ACTIVE_ITEM type)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == ACTIVE_ITEM.NONE)
            {
                slots[i] = type;        //해당 타입의 아이템을 슬롯에 장착
                UIManager.i.SetItemSlotUI(i, type);     //ui 갱신
                return;                 //메소드를 빠져나감
            }
        }

        //슬롯이 꽉 찻을 경우 한칸씩 앞으로 밀고 새 아이템을 마지막 슬롯에 장착.
        slots[0] = slots[1];
        slots[1] = slots[2];
        slots[2] = type;

        for(int i = 0; i < slots.Length; i++)
        {
            //모든 슬롯 UI 갱신
            UIManager.i.SetItemSlotUI(i, slots[i]);
        }
    }

    void UseItem(int sid)
    {
        if (slots[sid] == ACTIVE_ITEM.NONE) return;
              
        //아이템 사용
         Instantiate(items[(int)slots[sid] - 1], transform.position, default,
                              slots[sid] == ACTIVE_ITEM.SHIELD ? transform : null);

        //사용한 아이템이 실드일 경우
        if (slots[sid] == ACTIVE_ITEM.SHIELD) PlayerManager.i.pc.SetShield(true);

        slots[sid] = ACTIVE_ITEM.NONE;      //슬롯 비워줌
        UIManager.i.SetItemSlotUI(sid, ACTIVE_ITEM.NONE);       //ui 갱신
    }

}
