using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Timeline.TimelinePlaybackControls;


public class UIManager : MonoBehaviour
{
    public static UIManager i;

    Slider hpSlider;
    Text hpText;

    Slider lvSlider;
    Text lvText;


    GameObject slotUI;
    [SerializeField] Sprite[] itemImg = new Sprite[3];

    Text[] weaponUI;


    GameObject abSelectUI;
    Text[] abilityUI;
    

    private void Awake()
    {
        i = this;
    }

    private void OnEnable()
    {
        hpSlider = GameObject.Find("HpSlider").GetComponent<Slider>();
        hpText = hpSlider.GetComponentInChildren<Text>();
        slotUI = GameObject.Find("ItemSlotUI");
        weaponUI = GameObject.Find("WeaponUI").GetComponentsInChildren<Text>();

        lvSlider = GameObject.Find("LevelUI").GetComponent<Slider>();
        lvText = lvSlider.GetComponentInChildren<Text>();
        abSelectUI = GameObject.Find("AbilitySelectUI");

        Transform contents = abSelectUI.transform.GetChild(0).GetChild(0);

        for (int i = 0; i < contents.childCount;i++)
        {
            if (contents.GetChild(i).TryGetComponent<Button>(out var btn))
            {
                int temp = i;

                btn.onClick.AddListener(() =>
                {
                    contents.GetChild(temp).GetComponent<Animator>().SetTrigger("Select");
                    PlayerManager.i.SetAbility((ABILITY)temp);                    
                });
            }
        }
   

        abilityUI = GameObject.Find("AbilityUI").GetComponentsInChildren<Text>();
    }
      

    public void SetHp(int hp,  int mHp = 0)
    {
        if(mHp > 0)
        {
            hpSlider.maxValue = mHp;
        }

        hpSlider.value = hp;
        hpText.text = "HP:" + hp;
    }

    public void SetItemSlotUI(int sid, ACTIVE_ITEM type)
    {
        Image img = slotUI.transform.GetChild(sid).GetChild(0).GetComponent<Image>();
        Text txt = slotUI.transform.GetChild(sid).GetComponentInChildren<Text>();

        if (type == ACTIVE_ITEM.NONE) img.enabled = false;  //이미지 비활성화
        else
        {
            img.sprite = itemImg[(int)type - 1];    //이미지 변경
            img.enabled = true;                 //이미지 컴포넌트 활성화         
        }

        txt.text = type.ToString();             //이름 변경
    }

    public void SetWeaponUI(WEAPON type=WEAPON.NORMAL, int ammo = 0, bool change = false)
    {
        if(change) weaponUI[0].text = type.ToString();      //무기 이름 변경
        weaponUI[1].text = ammo.ToString();                 //총알 발수 갱신
    }


    public void SetLevelUI(int lv, int exp, int rexp = 0)
    {
        if (rexp != 0) lvSlider.maxValue = rexp;

        lvSlider.value = exp;       
        lvText.text = "LEVEL " + lv + "  " + exp + "/" + lvSlider.maxValue;
    }


    public void SetAbilitySelectUI(bool isOn)
    {            
        Transform contents = abSelectUI.transform.GetChild(0).GetChild(0);

        if (isOn)
        {
            //어빌리트 UI 오브젝트 활성화
            abSelectUI.transform.GetChild(0).gameObject.SetActive(isOn);
            int cnt = 3;

            while (true)
            {
                int temp = Random.Range(0, 5);      //다섯개의 능력치 중 하나 선택

                if (contents.GetChild(temp).gameObject.activeInHierarchy) continue; //해당 카드가 이미 선택된 상태
                else
                {
                    contents.GetChild(temp).gameObject.SetActive(true);             //카드 활성화                                        
                    cnt--;
                }

                if (cnt == 0) break;         //카드를 다 뽑았으면 브레이크~
            }
        }
        else
        {
          

            StartCoroutine(SetAbilitySelectUICor());
        }
    }

    IEnumerator SetAbilitySelectUICor()
    {
        Transform contents = abSelectUI.transform.GetChild(0).GetChild(0);

        yield return new WaitForSeconds(0.01f);

        for (int i = 0; i < contents.childCount; i++)
        {           
            //contents.GetChild(i).gameObject.SetActive(false);
            if(contents.GetChild(i).GetComponent<Button>().enabled)
            contents.GetChild(i).GetComponent<Animator>().SetBool("isOn", false);
        }

        yield return new WaitForSeconds(1.5f);
        abSelectUI.transform.GetChild(0).gameObject.SetActive(false);

        for(int i = 0; i < contents.childCount; i++)
        {
            //모든 카드 비활성화
            contents.GetChild(i).gameObject.SetActive(false);
        }
    }


    public void SetAbilityUI(ABILITY ab, int lv)
    {
        abilityUI[(int)ab].text = ab.ToString() + " LV." + lv;
    }
}
