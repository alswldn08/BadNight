using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class MoveController : MonoBehaviour
{
    [SerializeField] float speed = 4;       //이동속도
    [SerializeField] float rotSpeed = 10;   //회전속도
    Vector3 movement;

    Rigidbody rb;

    Ray ray;
    RaycastHit hit;

    int floorMask;
    Camera cam;

    Animator anit;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anit = GetComponent<Animator>();    
        floorMask = LayerMask.GetMask("Floor");
        cam = Camera.main;
    }

    private void FixedUpdate()
    {
        if (PlayerManager.i.isDead) return;

        Move();
        Rotation();
        ResetVelocity();
    }

    void Move()
    {
        movement.Set(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        //입력이 없다면 0. 입력 시 바로 1 또는 -1 반환.

        movement = movement.normalized * speed * Time.deltaTime;

        rb.MovePosition(transform.position + movement);
               
        anit.SetBool("isMove", movement != Vector3.zero);
    }

    void Rotation()
    {
        ray = cam.ScreenPointToRay(Input.mousePosition);

        //Debug.DrawRay(ray.origin, ray.direction * 100);

        if(Physics.Raycast(ray, out hit, Mathf.Infinity, floorMask))
        {
            //Debug.Log(hit.collider.gameObject.name);

            Vector3 dir = hit.point - transform.position;

            Quaternion rot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, rotSpeed * Time.deltaTime);
        }
    }

    void ResetVelocity()
    {
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}
