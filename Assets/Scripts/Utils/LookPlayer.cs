using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookPlayer : MonoBehaviour
{

    void LateUpdate()
    {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player.activeInHierarchy)
            {
                Vector3 target = new Vector3(player.transform.position.x, gameObject.transform.position.y, player.transform.position.z);
                gameObject.transform.LookAt(target);
            }
    }
}
