using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InFrontOfPlayer : MonoBehaviour
{
    public GameObject target;
    public float degree;

    // Update is called once per frame
    void Update()
    {
        if (target)
        {
            Vector3 direction = new Vector3(target.transform.position.x, this.transform.position.y + degree, target.transform.position.z);
            transform.LookAt(direction);
        }
    }
}
