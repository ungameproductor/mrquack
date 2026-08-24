using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Firefly : MonoBehaviour
{

    private GameObject head;
    private Animator anim;
    public Transform restartPosition;
    public bool interact;
    public float timeToReturn;
    public float speed;
    public float currentTime;

    // Start is called before the first frame update
    void Start()
    {
        head = GameObject.FindGameObjectWithTag("Head");
        anim = GetComponent<Animator>();
        interact = false;
        currentTime = timeToReturn;
    }

    // Update is called once per frame
    void Update()
    {
        if (interact == true)
        {
            currentTime -= Time.deltaTime;
            if (currentTime <= 0)
            {
                anim.SetBool("interact", false);
                transform.position = Vector3.MoveTowards(transform.TransformPoint(Vector3.zero), restartPosition.transform.position, speed * Time.deltaTime);
                transform.LookAt(restartPosition.transform.TransformPoint(Vector3.zero), Vector3.up);

                if (this.gameObject.transform.position == restartPosition.position)
                {
                    interact = false;
                    this.gameObject.tag = "Untagged";
                    SphereCollider sphere = GetComponent<SphereCollider>();
                    sphere.enabled = true;
                    currentTime = timeToReturn;
                }
            }
            else
            {
                head = GameObject.FindGameObjectWithTag("Head");
                transform.position = Vector3.MoveTowards(transform.TransformPoint(Vector3.zero), head.transform.TransformPoint(Vector3.zero), speed * Time.deltaTime);
                transform.LookAt(head.transform.TransformPoint(Vector3.zero), Vector3.up);
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            interact = true;
            anim.SetBool("interact", true);
            SphereCollider sphere = GetComponent<SphereCollider>();
            sphere.enabled = false;
            this.gameObject.tag = "Firefly";
        }
    }
}
