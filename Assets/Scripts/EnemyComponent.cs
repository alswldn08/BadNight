using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyComponent : MonoBehaviour
{
    [SerializeField] int hp = 100;
    [SerializeField] int atk = 10;
    [SerializeField] float atkRate = 0.2f;
    [SerializeField] int exp = 20;

    bool canAttack = true;

    Animator anit;
    public bool IsDead { get; private set; } = false;

    [SerializeField] Material[] materials = new Material[2];
    SkinnedMeshRenderer smr;
    CapsuleCollider capsuleCollider;
    EnemyMoveComponent moveComponent; // 캐싱 추가

    int maxHp;
    EnemySpawnComponent spawnOwner;

    WaitForSeconds hitColorWait; // 코루틴 캐싱

    void Awake()
    {
        maxHp = hp;
        capsuleCollider = GetComponent<CapsuleCollider>();
        anit = GetComponent<Animator>();
        smr = GetComponentInChildren<SkinnedMeshRenderer>();
        moveComponent = GetComponent<EnemyMoveComponent>();

        hitColorWait = new WaitForSeconds(0.1f); // 미리 캐싱
    }

    public void SetSpawnOwner(EnemySpawnComponent owner)
    {
        spawnOwner = owner;
    }

    public void ResetForSpawn()
    {
        StopAllCoroutines();

        hp = maxHp;
        IsDead = false;
        canAttack = true;

        capsuleCollider.enabled = true;

        if (materials != null && materials.Length > 0 && materials[0] != null)
        {
            smr.material = materials[0];
        }

        anit.Rebind();
        anit.Update(0f);

        if (moveComponent != null)
        {
            moveComponent.ResetForSpawn();
        }
    }

    public void TakeDamage(int dmg)
    {
        if (IsDead) return;

        hp -= dmg;
        EffectManager.i.CreateFx(FX_TYPE.DAMAGE_FONT, transform.position, dmg);
        StartCoroutine(SetColor());

        if (hp <= 0) Death();
    }

    void Death()
    {
        IsDead = true;
        anit.SetTrigger("Death");

        if (moveComponent != null)
        {
            moveComponent.SetStopFollow();
        }

        capsuleCollider.enabled = false;
        PlayerManager.i.GetExp(exp);
    }

    public void StartSinking()
    {
        StartCoroutine(Sink());
    }

    IEnumerator Sink()
    {
        float t = 2;

        while (t > 0)
        {
            t -= Time.deltaTime;
            transform.Translate(Vector3.down * 0.5f * Time.deltaTime);
            yield return null; // WaitForEndOfFrame 대신 null 사용 (가비지 생성 안함)
        }

        if (spawnOwner != null)
        {
            spawnOwner.ReturnEnemy(gameObject);
        }
        else
        {
            Destroy(gameObject); // 풀 소속이 아니면 삭제
        }
    }

    IEnumerator SetColor()
    {
        smr.material = materials[1];
        yield return hitColorWait; // 캐싱된 WaitForSeconds 사용
        smr.material = materials[0];
    }

    private void OnCollisionStay(Collision collision)
    {
        if (!canAttack) return;

        if (collision.collider.CompareTag("Player"))
        {
            PlayerManager.i.pc.TakeDamage(atk);
            StartCoroutine(SetAttack());
        }
        else if (collision.collider.CompareTag("Shield"))
        {
            // GetComponentInChildren 대신 충돌체 자체나 부모에서 TryGetComponent로 찾는 것이 빠름
            if (collision.gameObject.TryGetComponent<ShieldComponent>(out var shield))
            {
                shield.TakeDamage(atk);
                StartCoroutine(SetAttack());
            }
            // 만약 ShieldComponent가 무조건 자식에 있다면 구조 변경을 권장하지만, 일단 아래 방법이 안전합니다.
            // else if (collision.gameObject.GetComponentInParent<ShieldComponent>() != null) ...
        }
    }

    IEnumerator SetAttack()
    {
        canAttack = false;
        yield return new WaitForSeconds(atkRate); // 공격 속도는 바뀔 수 있으므로 유지하거나, 고정이라면 캐싱
        canAttack = true;
    }
}