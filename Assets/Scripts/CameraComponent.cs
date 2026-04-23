using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraComponent : MonoBehaviour
{
    Transform player;
    Vector3 offset;
    [SerializeField] float lerpSpeed = 5;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player").transform;
        offset = transform.position - player.position;
    }

    private void LateUpdate()
    {
        //transform.position = player.position + offset;  
        transform.position = Vector3.Lerp(transform.position, 
            player.position + offset, lerpSpeed * Time.deltaTime);
    }
}
