using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateAround : MonoBehaviour
{
    [Header("Setting")]
    private Vector3 rotatePoint;
    public float angle;
    public float speed;

    private void Start()
    {
        rotatePoint = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y + 3, gameObject.transform.position.z);
    }
    // Update is called once per frame
    void Update()
    {
        this.gameObject.transform.RotateAround(rotatePoint, this.transform.forward,angle * speed * Time.deltaTime);
    }
}
