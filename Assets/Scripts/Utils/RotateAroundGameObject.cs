using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateAroundGameObject : MonoBehaviour
{
    [SerializeField] private Camera cam;

    private Vector3 previousPosition;
    public GameObject gameObject;
    public float speed;
    // Update is called once per frame
    void Update()
    {
        cam.transform.LookAt(gameObject.transform.position);

        cam.transform.RotateAround(gameObject.transform.position, new Vector3(0, -1, 0), speed);
    }
}
