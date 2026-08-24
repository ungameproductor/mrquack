using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fungus;

public class Erik : MonoBehaviour
{
    private GameObject player;
    private PlayerInput playerInput;
    private GameManager gameManager;
    private Animator anim;
    private AudioSource audioSource;
    private GameObject mainCam;

    [Header("Panel")]
    public GameObject ErikFlowchart, ErikFlowchartNight;
    public GameObject interactPanel;
    public Flowchart erikFlow, erikFlow2, erikFlow3;
    public GameObject shopPanel;

    [Header("Other")]
    public AudioClip sound;
    public bool talking;
    public bool interact;
    public int chestvalue;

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
        ErikFlowchart.SetActive(false);
        ErikFlowchartNight.SetActive(false);
        interact = false;

        chestvalue = PlayerPrefs.GetInt("chest");
        ControlQuest();
    }

    // Update is called once per frame
    void Update()
    {
       // chestvalue = PlayerPrefs.GetInt("chest");
        if (interact == true)
        {
            if (talking == true)
            {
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
            interactPanel.SetActive(false);
            interact = false;
        }
    }
    void Talking()
    {
        if (questManager.state == "day")
        {
            ErikFlowchart.SetActive(true);
            ErikFlowchartNight.SetActive(false);
        }
        if (questManager.state == "night")
        {
            ErikFlowchart.SetActive(false);
            ErikFlowchartNight.SetActive(true);
        }
        playerInput.enabled = false;
        FreezePosition();
        mainCam.GetComponent<Animator>().SetBool("cam5", true);
    }
    public void EndTalking()
    {
        gameManager.CursorOff();
        talking = false;
        playerInput.enabled = true;
        ErikFlowchart.SetActive(false);
        ErikFlowchartNight.SetActive(false);
        StopFreezePosition();
        mainCam.GetComponent<Animator>().SetBool("cam5", false);

        erikFlow.SetBooleanVariable("talking", false);
        erikFlow2.SetBooleanVariable("talking", false);
        erikFlow3.SetBooleanVariable("talking", false);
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
    
    public void OpenShop()
    {
        gameManager.CursorOn();
        shopPanel.SetActive(true);
    }
    public void CloseShop()
    {
        gameManager.EnablePlayerInputs();
        EndTalking();
        shopPanel.GetComponent<Animator>().SetTrigger("close");
        StartCoroutine(WaitToClose());
    }
    IEnumerator WaitToClose()
    {
        yield return new WaitForSeconds(1f);
        shopPanel.SetActive(false);
    }

    public void QuestComplete()
    {
        if (PlayerPrefs.GetInt("chest") == 3)
        {
            erikFlow.SetBooleanVariable("allDone4", true);
        }
    }
    public void ControlQuest()
    {
        if (PlayerPrefs.GetInt("chest") == 1)
        {
            erikFlow.SetBooleanVariable("questAccepted", true);
        }
        else if (PlayerPrefs.GetInt("chest") == 2)
        {
            erikFlow.SetBooleanVariable("questAccepted", true);
            erikFlow.SetBooleanVariable("chestDone", true);
        }
        else if (PlayerPrefs.GetInt("chest") == 3)
        {
            erikFlow.SetBooleanVariable("allDone4", true);
        }
    }
}
