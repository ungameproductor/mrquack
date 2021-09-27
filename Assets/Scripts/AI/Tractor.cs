using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tractor : MonoBehaviour
{
    [Header("Components")]
    public GameObject PS;
    private Rigidbody rigidbody;
    private GameObject player;

    [Header("Points")]
    public Transform target;
    public Transform restartPos;
    public Quaternion targetAngles;
    public Quaternion currentAngle;

    [Header("Variables")]
    public bool contact;
    public bool timer;
    public string state;
    public float speed;
    public int directionNumber;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        rigidbody = GetComponent<Rigidbody>();
        restartPos.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
    }
    // Start is called before the first frame update
    void Start()
    {
        contact = false;
        timer = false;
        directionNumber = 0;
        state = "move";
    }

    // Update is called once per frame
    void Update()
    {
        if(contact == false)
        {
            if(state == "idle")
            {
                ParticleSystem[] PSS = PS.GetComponentsInChildren<ParticleSystem>();
                foreach(ParticleSystem ps in PSS)
                {
                    ps.Stop();
                }
            }
            if(state == "move")
            {
                timer = false;
                ParticleSystem[] PSS = PS.GetComponentsInChildren<ParticleSystem>();
                foreach (ParticleSystem ps in PSS)
                {
                    ps.Play();
                }
                if (gameObject.transform.position == target.TransformPoint(Vector3.zero) || gameObject.transform.position == restartPos.TransformPoint(Vector3.zero))
                {
                    state = "rotate";
                }
                if (directionNumber == 0)
                {
                    targetAngles = Quaternion.Euler(0, 180, 0);
                    gameObject.transform.position = Vector3.MoveTowards(transform.position, target.TransformPoint(Vector3.zero), speed * Time.deltaTime);
                }
                if(directionNumber == 1)
                {
                    targetAngles = Quaternion.Euler(0, 0, 0);
                    gameObject.transform.position = Vector3.MoveTowards(transform.position, restartPos.TransformPoint(Vector3.zero), speed * Time.deltaTime);
                }

            }
            if(state == "rotate")
            {
                if (timer == true)
                {
                    state = "move";
                    ChangeDirectionNumber();
                }
                else
                {
                    transform.rotation = Quaternion.Lerp(transform.rotation, targetAngles, 0.2f);
                    StartCoroutine(Timer());
                    currentAngle = this.transform.rotation;
                }
            }
        }
        else
        {
            ParticleSystem[] PSS = PS.GetComponentsInChildren<ParticleSystem>();
            foreach (ParticleSystem ps in PSS)
            {
                ps.Stop();
            }
            StartCoroutine(WaitForContact());
        }
    }
    IEnumerator Timer()
    {
        yield return new WaitForSeconds(3);
        timer = true;
    }
    IEnumerator WaitForContact()
    {
        yield return new WaitForSeconds(3);
        contact = false;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && contact == false)
        {
            state = "idle";
            BoxCollider box = GetComponent<BoxCollider>();
            box.enabled = false;
            contact = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        state = "move";
        BoxCollider box = GetComponent<BoxCollider>();
        box.enabled = true;
        contact = false;
    }

    public void ChangeDirectionNumber()
    {
        if (directionNumber == 0)
            directionNumber = 1;
        else
            directionNumber = 0;
    }
}
