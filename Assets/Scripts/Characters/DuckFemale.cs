using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Fungus;

public class DuckFemale : MonoBehaviour
{

    private GameObject player;
    private PlayerInput playerInput;
    private GameManager gameManager;
    private Animator anim;
    private AudioSource audioSource;
    private GameObject mainCam;

    [Header("Panel")]
    public GameObject DuckFemaleFlowchart, DuckFemaleFlowchartNight;
    public GameObject interactPanel;
    public Flowchart melanieFlow, melanieFlow2, melanieFlow3;

    [Header("Other")]
    public string state;
    public AudioClip sound;
    public bool talking;
    public bool interact;

    public int statueValue;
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
        anim = this.GetComponent<Animator>();
        DuckFemaleFlowchart.SetActive(false);
        DuckFemaleFlowchartNight.SetActive(false);
        interact = false;
        state = "circlewalk";

        ControlQuest();
    }

    // Update is called once per frame
    void Update()
    {
        statueValue = PlayerPrefs.GetInt("statue");

        if (state == "circlewalk")
        {
            anim.SetBool("circlewalk", true);
        }
        if(state == "idle")
        {
            anim.SetBool("circlewalk", false);
        }

        if(interact == true)
        {
            state = "idle";
            if (talking == true)
            {
                GameObject target = GameObject.FindGameObjectWithTag("Head");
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
            interactPanel.SetActive(true);
            interact = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            state = "circlewalk";
            interactPanel.SetActive(false);
            interact = false;
        }
    }
    void Talking()
    {
        if (questManager.state == "day")
        {
            DuckFemaleFlowchart.SetActive(true);
            DuckFemaleFlowchartNight.SetActive(false);
        }
        if (questManager.state == "night")
        {
            DuckFemaleFlowchart.SetActive(false);
            DuckFemaleFlowchartNight.SetActive(true);
        }
        playerInput.enabled = false;
        FreezePosition();
        mainCam.GetComponent<Animator>().SetBool("cam2", true);
    }
    public void EndTalking()
    {
        talking = false;
        playerInput.enabled = true;
        DuckFemaleFlowchart.SetActive(false);
        DuckFemaleFlowchartNight.SetActive(false);
        StopFreezePosition();
        mainCam.GetComponent<Animator>().SetBool("cam2", false);
        if (melanieFlow.GetBooleanVariable("allDone2") == false)
            state = "circlewalk";
        else
            state = "idle";

        melanieFlow.SetBooleanVariable("talking", false);
        melanieFlow2.SetBooleanVariable("talking", false);
        melanieFlow3.SetBooleanVariable("talking", false);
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
    public void QuestComplete()
    {
        if (PlayerPrefs.GetInt("statue") == 5)
        {
            melanieFlow.SetBooleanVariable("allDone2", true);
        }
    }
    public void ControlQuest()
    {
        if (PlayerPrefs.GetInt("statue") == 1 || PlayerPrefs.GetInt("statue") == 2 || PlayerPrefs.GetInt("statue") == 3)
        {
            melanieFlow.SetBooleanVariable("questAccepted", true);
        }
        else if (PlayerPrefs.GetInt("statue") == 4)
        {
            melanieFlow.SetBooleanVariable("questAccepted", true);
            melanieFlow.SetBooleanVariable("statueDone", true);
        }
        else if (PlayerPrefs.GetInt("statue") == 5)
        {
            melanieFlow.SetBooleanVariable("allDone2", true);
        }
    }
}
