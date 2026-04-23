using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShieldComponent : MonoBehaviour
{
    [SerializeField] int maxHp = 30;
    int hp = 0;

    MeshRenderer mr;
    [SerializeField] Material[] materials = new Material[2];

    TextMesh hpText;

    // Start is called before the first frame update
    void Start()
    {      
        hpText = GetComponentInChildren<TextMesh>();
        mr = GetComponentInChildren<MeshRenderer>();

        SetHp();
    }

    public void TakeDamage(int dmg)
    {
        hp -= dmg;
        StartCoroutine(SetColor());
        hpText.text = hp.ToString();

        if (hp <= 0)
        {
            PlayerManager.i.pc.SetShield(false);
            Destroy(gameObject);
        }
    }

    IEnumerator SetColor()
    {
        mr.material = materials[1];
        yield return new WaitForSeconds(0.1f);
        mr.material = materials[0];
    }

    private void Update()
    {
        //회전 축 고정
        transform.rotation = Quaternion.identity;
    }

    void SetHp()
    {
        //hp 초기화
        hp = maxHp;
        hpText.text = hp.ToString();
    }
}
