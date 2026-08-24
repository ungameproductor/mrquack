using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Fungus;

public class Sophie : MonoBehaviour
{
    private GameObject player;
    private PlayerInput playerInput;
    private GameManager gameManager;
    private Animator anim;
    private AudioSource audioSource;
    private GameObject mainCam;
    private NavMeshAgent agent;
    public GameObject goldflowerObject;

    [Header("Panel")]
    public GameObject SophieFlowchart, SophieFlowchartNight;
    public GameObject interactPanel;
    public Flowchart sophieFlow, sophieFlow2, sophieFlow3;

    [Header("Other")]
    public string state;
    public AudioClip sound;
    public bool talking;
    public bool interact;

    public int goldenflowerValue;
    private QuestManager questManager;
    // Start is called before the first frame update
    void Start()
    {
        questManager = GameObject.FindGameObjectWithTag("QuestManager").GetComponent<QuestManager>();
        player = GameObject.FindGameObjectWithTag("Player");
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        playerInput = player.GetComponent<PlayerInput>();
        mainCam = GameObject.FindGameObjectWithTag("MainCamera");
        audioSource = GetComponent<AudioSource>();
        anim = this.gameObject.GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        SophieFlowchart.SetActive(false);
        SophieFlowchartNight.SetActive(false);
        interact = false;
        state = "idle";
        goldflowerObject.SetActive(false);

        goldenflowerValue = PlayerPrefs.GetInt("goldflower");

        ControlQuest();
    }

    // Update is called once per frame
    void Update()
    {
        if (state == "idle")
        {
            anim.SetBool("excited", false);
        }

        if (interact == true)
        {
            if (talking == true)
            {
                this.transform.LookAt(player.transform.TransformPoint(Vector3.zero));
                playerInput.StopMovement();
                gameManager.CursorOn();
            }
            else
            {
                playerInput.PlayMovement();
                gameManager.CursorOff();
            }
        }
        else
        {
            anim.SetBool("excited", true);
        }
    }

    private void OnMouseOver()
    {
        if(talking == false)
        {
            if (Input.GetMouseButtonDown(1) && interact == true)
            {
                interactPanel.SetActive(false);
                talking = true;
                Talking();
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            state = "idle";
            interactPanel.SetActive(true);
            interact = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            interactPanel.SetActive(false);
            interact = false;
            StartCoroutine(WaitForMove());
        }
    }

    void Talking()
    {
        if (questManager.state == "day")
        {
            SophieFlowchart.SetActive(true);
            SophieFlowchartNight.SetActive(false);
            mainCam.GetComponent<Animator>().SetBool("cam4", true);
        }
        if (questManager.state == "night")
        {
            SophieFlowchart.SetActive(false);
            SophieFlowchartNight.SetActive(true);
            mainCam.GetComponent<Animator>().SetBool("cam7", true);
        }
        playerInput.enabled = false;
        FreezePosition();

    }
    public void EndTalking()
    {
        state = "idle";
        talking = false;
        playerInput.enabled = true;
        SophieFlowchart.SetActive(false);
        SophieFlowchartNight.SetActive(false);
        StopFreezePosition();
        mainCam.GetComponent<Animator>().SetBool("cam4", false);
        mainCam.GetComponent<Animator>().SetBool("cam7", false);

        sophieFlow.SetBooleanVariable("talking", false);
        sophieFlow2.SetBooleanVariable("talking", false);
        sophieFlow3.SetBooleanVariable("talking", false);
    }

    public void FreezePosition()
    {
        player.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezePositionY;
        this.gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
    }
    public void StopFreezePosition()
    {
        player.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
        this.gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    public void TalkAnim()
    {
        anim.SetTrigger("talk");
    }
    IEnumerator WaitForMove()
    {
        yield return new WaitForSeconds(1f);
        state = "dance";
    }
    public void QuestComplete()
    {
        if (PlayerPrefs.GetInt("goldflower") == 3)
        {
            sophieFlow.SetBooleanVariable("allDone3", true);
        }
    }
    public void ControlQuest()
    {
        if (PlayerPrefs.GetInt("goldflower") == 1)
        {
            sophieFlow.SetBooleanVariable("questAccepted", true);
            goldflowerObject.SetActive(true);
        }
        else if (PlayerPrefs.GetInt("goldflower") == 2)
        {
            sophieFlow.SetBooleanVariable("questAccepted", true);
            sophieFlow.SetBooleanVariable("flowerDone", true);
        }
        else if (PlayerPrefs.GetInt("goldflower") == 3)
        {
            sophieFlow.SetBooleanVariable("allDone3", true);
        }
    }
}
