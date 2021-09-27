using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OrbGraveyard : MonoBehaviour
{
    [Header("Variables")]
    public bool trigger;
    public bool interactGate;
    public float speed;
    public int value; // 1 FIRE - 2 ICE - 3 WIND - 4 THUNDER
    public float distanceToLose;

    [Header("UI")]
    public GameObject infoPanel;
    public Text infoText;
    public string info1,info2;

    private AudioSource audioSource;
    public AudioClip clip;

    private GameObject player;
    private AnimationScript animationScript;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        animationScript = GetComponent<AnimationScript>();
        audioSource = GetComponent<AudioSource>();
        interactGate = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(trigger == true && interactGate == false)
        {
            GameObject head = GameObject.FindGameObjectWithTag("Head");
            transform.position = Vector3.MoveTowards(transform.TransformPoint(Vector3.zero), head.transform.TransformPoint(Vector3.zero), speed * Time.deltaTime);
            transform.LookAt(head.transform.TransformPoint(Vector3.zero), Vector3.up);

            float distance = (head.transform.TransformPoint(Vector3.zero) - transform.position).magnitude;
            if(distance >= distanceToLose)
            {
                StartCoroutine(Information2());
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && trigger == false)
        {
            DisableScript();
            StartCoroutine(Information1());
            trigger = true;
        }
    }
    private void DisableScript()
    {
        animationScript.enabled = false;
    }
    private void EnableScript()
    {
        animationScript.enabled = true;
    }
    IEnumerator Information1()
    {
        audioSource.PlayOneShot(clip, 0.6f);
        infoPanel.SetActive(true);
        infoText.text = info1.ToString();
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(false);
    }

    IEnumerator Information2()
    {
        audioSource.PlayOneShot(clip, 0.6f);
        EnableScript();
        trigger = false;
        infoPanel.SetActive(true);
        infoText.text = info2.ToString();
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(false);
    }
}
