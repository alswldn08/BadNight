using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Threading;
using UnityEngine;


public enum ABILITY
{
    ATK,
    ASPD,
    CRI,
    SPD,
    MHP
}

public class AbiliyLevel
{
    public int atkLv = 1;
    public int aspdLv = 1;
    public int criLv = 1;
    public int spdLv = 1;
    public int mhpLv = 1;
}

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager i;

    public MoveController mc { get; private set; }
    public ShootComponent sc { get; private set; }
    public PlayerComponent pc { get; private set; }

    public ItemSlotComponent isc { get; private set; }

    public bool isDead { get; private set; } = false;


    int exp = 0;        //경험치
    int lv = 1;         //현재 레벨

    [SerializeField] int nextLvExp = 100;       //다음 레벨업까지의 요구 경험치
    [SerializeField] int addLvExp = 10;         //레벨업 시 증가하는 요구 경험치 량

    public int[] abLv { get; private set; } = new int[5] {1,1,1,1,1};  //각 능력치의 레벨을 담아둘 배열


    private void Awake()
    {
        i = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        mc = GetComponent<MoveController>();
        sc = GetComponent<ShootComponent>();
        pc = GetComponent<PlayerComponent>();
        isc = GetComponent<ItemSlotComponent>();

       
        UIManager.i.SetLevelUI(lv, exp, nextLvExp);
    }

    public void SetDeath()
    {
        isDead = true;
    }

    public void GetExp(int val)
    {
        exp += val;
       
        if(exp >= nextLvExp) LevelUp();       
        else UIManager.i.SetLevelUI(lv, exp);//UI 갱신
    }

    void LevelUp()
    {
        int temp = exp > nextLvExp ? exp - nextLvExp : 0;

        lv++;                   //레벨업.
        exp = temp;             //경험치 초기화
        nextLvExp += addLvExp;  //요구 레벨업 경험치량 증가

        UIManager.i.SetAbilitySelectUI(true);           //어빌리티 선택 UI 활성화
        UIManager.i.SetLevelUI(lv, exp, nextLvExp);     //UI 갱신

        Time.timeScale = 0;     //게임 일시 정지
    }

    public void SetAbility(ABILITY ab)
    {
        //해당 타입의 능력치 업그레이드
        abLv[(int)ab]++;
        UIManager.i.SetAbilityUI(ab, abLv[(int)ab]);    //어빌리티 UI 갱신
        UIManager.i.SetAbilitySelectUI(false);          //어빌리티 선택 UI 비활성화

        Time.timeScale = 1;     //게임 시작
    }
}
