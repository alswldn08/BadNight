using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyMoveComponent : MonoBehaviour
{
    Rigidbody rb;
    NavMeshAgent nmAgent;
    Transform player;

    [SerializeField] float speed = 1;

    float pathUpdateDelay = 0.15f; // 경로 갱신 주기
    float pathUpdateTimer = 0f;

    void Awake()
    {
        // Awake에서 미리 캐싱
        rb = GetComponent<Rigidbody>();
        nmAgent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        // 플레이어 캐싱 (PlayerManager가 싱글톤이라면 PlayerManager.i.transform 을 쓰는 것이 GameObject.Find보다 좋습니다)
        GameObject playerObj = GameObject.Find("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    void Update()
    {
        if (!nmAgent.enabled || player == null) return;

        // 매 프레임이 아닌 일정 주기마다 경로 갱신 (성능 최적화)
        pathUpdateTimer += Time.deltaTime;
        if (pathUpdateTimer >= pathUpdateDelay)
        {
            nmAgent.SetDestination(player.position);
            pathUpdateTimer = 0f;
        }

        ResetVelocity();
    }

    public void SetStopFollow()
    {
        nmAgent.enabled = false;
    }

    public void ResetForSpawn()
    {
        if (!nmAgent.enabled)
        {
            nmAgent.enabled = true;
        }

        // 목적지 초기화
        nmAgent.ResetPath();
        pathUpdateTimer = pathUpdateDelay; // 스폰 즉시 경로 갱신하도록 설정

        ResetVelocity();
    }

    void ResetVelocity()
    {
        // 팁: NavMeshAgent를 사용 중이라면 Rigidbody를 'Is Kinematic = true'로 설정하는 것이
        // 물리 엔진의 간섭을 막아 매 프레임 Velocity를 강제로 0으로 만드는 것보다 성능상 더 이득입니다.
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}