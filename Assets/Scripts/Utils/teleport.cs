using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class teleport : MonoBehaviour
{
    public GameObject player;
    public Transform target;

    void OnTriggerEnter(Collider other)       
    {
        if(other.gameObject.tag =="Player")
        {
            player.transform.position = target.transform.position;
        }
    }
}
