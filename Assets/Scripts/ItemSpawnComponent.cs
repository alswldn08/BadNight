using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

public class ItemSpawnComponent : MonoBehaviour
{
    [SerializeField] float minX = 0;
    [SerializeField] float maxX = 0;
    [SerializeField] float minZ = 0;
    [SerializeField] float maxZ = 0;

    [SerializeField] GameObject[] activeItems;      //액티브 아이템 배열
    [SerializeField] GameObject[] weaponItems;      //무기 아이템 배열

    List<GameObject[]> itemList = new List<GameObject[]>();     //아이템 배열들을 담아둘 리스트

    [SerializeField] float spawnRate = 7;

    Vector3 pos;
    Ray ray;
    RaycastHit hit;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(StartSpawn());

        //아이템 배열을 리스트에 등록
        itemList.Add(activeItems);
        itemList.Add(weaponItems);
    }

    Vector3 SetPosition()
    {
        while (true)
        {
            pos = new Vector3(Random.Range(minX, maxX), 10, Random.Range(minZ, maxZ));

            ray.origin = pos;               //광선 시작 지점
            ray.direction = Vector3.down;   //광선 진행 방향

            if(Physics.Raycast(ray, out hit, 20))
            {
                if (hit.collider.CompareTag("Floor")) break;               
            }
        }

        return hit.point;
    }

    void Spawn()
    {
        GameObject item = null;
        int num = Random.Range(0, itemList.Count);

        //if (num == 0)
        //{
        //    item = activeItems[Random.Range(0, activeItems.Length)];
        //}
        //else if (num == 1)
        //{
        //    item = weaponItems[Random.Range(0, weaponItems.Length)];
        //}
        //else if(num == 2)
        //{

        //}

        //num에 해당하는 인덱스로 리스트 배열 요소에 접근 후
        //그 배열 요소의 크기 범위만큼 랜덤하게 요소 접근
        item = itemList[num][Random.Range(0, itemList[num].Length)];

        //아이템 생성
        Instantiate(item, SetPosition(), default);
    }

    IEnumerator StartSpawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnRate);
            Spawn ();
        }
    }
}
