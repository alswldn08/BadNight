using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnComponent : MonoBehaviour
{
    [SerializeField] GameObject[] enemyPrefabs;
    [SerializeField] float spawnRate = 2;
    [SerializeField] int initialPoolSize = 10;

    // [추가] 몬스터들을 관리할 부모 오브젝트
    [SerializeField] Transform monsterContainer;

    Vector3[] spawnPos = new Vector3[4];
    readonly Queue<GameObject> enemyPool = new Queue<GameObject>();

    void Start()
    {
        // 부모 오브젝트가 지정되지 않았다면 경고 메시지 출력
        if (monsterContainer == null)
        {
            Debug.LogWarning("Monster Container가 할당되지 않았습니다! 하이어라키에 빈 오브젝트를 생성해 넣어주세요.");
        }

        GameObject pos = GameObject.Find("SpawnPos");
        for (int i = 0; i < pos.transform.childCount && i < 4; i++)
        {
            spawnPos[i] = pos.transform.GetChild(i).position;
        }

        InitializePool();
        StartCoroutine(StartSpawn());
    }

    void InitializePool()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            GameObject enemy = CreateNewEnemy();
            enemy.SetActive(false);
            enemyPool.Enqueue(enemy);
        }
    }

    GameObject CreateNewEnemy()
    {
        // [수정] Instantiate 마지막 인자에 monsterContainer를 추가
        // 이렇게 하면 생성과 동시에 해당 오브젝트의 자식으로 들어갑니다.
        GameObject enemy = Instantiate(enemyPrefabs[0], Vector3.zero, Quaternion.identity, monsterContainer);

        if (enemy.TryGetComponent<EnemyComponent>(out var enemyComponent))
        {
            enemyComponent.SetSpawnOwner(this);
        }

        return enemy;
    }

    // ... 나머지 메서드는 그대로 유지 ...
    GameObject GetEnemyFromPool()
    {
        GameObject enemy;
        if (enemyPool.Count > 0) enemy = enemyPool.Dequeue();
        else enemy = CreateNewEnemy();

        enemy.SetActive(true);

        if (enemy.TryGetComponent<EnemyComponent>(out var enemyComponent))
        {
            enemyComponent.ResetForSpawn();
        }
        return enemy;
    }

    void Spawn()
    {
        Vector3 pos = spawnPos[Random.Range(0, spawnPos.Length)];
        GameObject enemy = GetEnemyFromPool();
        enemy.transform.SetPositionAndRotation(pos, Quaternion.identity);
    }

    public void ReturnEnemy(GameObject enemy)
    {
        enemy.SetActive(false);
        enemyPool.Enqueue(enemy);
    }

    IEnumerator StartSpawn()
    {
        WaitForSeconds wait = new WaitForSeconds(spawnRate);
        while (true)
        {
            yield return wait;
            Spawn();
        }
    }
}