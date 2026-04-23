using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

public enum ACTIVE_ITEM
{
    NONE,
    MINE,
    TURRET,
    SHIELD
}


public abstract class ItemComponent : MonoBehaviour
{
    [SerializeField] float destroyTime = 7;     //아이템 삭제 시간

    float rot = 0;
    [SerializeField] float rotSpeed = 150;
    Transform model;

    // Start is called before the first frame update
    void Start()
    {
        model = transform.GetChild(0);
        Destroy(gameObject, destroyTime);
    }

    // Update is called once per frame
    void Update()
    {
        model.rotation = Quaternion.Euler(0, rot += rotSpeed * Time.deltaTime, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            GetItem();
            Destroy(gameObject);
        }
    }

    //파생 클래스 내에서 재정의 할 추상 메소드
    protected abstract void GetItem();
}
