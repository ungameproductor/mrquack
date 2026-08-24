using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Fungus;

public class Duck1 : MonoBehaviour
{
    private GameObject player;
    private PlayerInput playerInput;
    private GameManager gameManager;
    private Animator anim;
    private AudioSource audioSource;
    private GameObject mainCam;

    [Header("Panel")]
    public GameObject Duck1Flowchart, Duck1FlowchartNight;
    public GameObject interactPanel;
    public Flowchart billyFlow,billyFlow2, billyFlow3;
    public GameObject gamePanel;
    public GameObject playerPanel;

    [Header("Other")]
    public string state;
    public AudioClip sound;
    public bool talking;
    public bool interact;
    public bool inGame;

    public int glassesValue;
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
        gamePanel.SetActive(false);
        Duck1Flowchart.SetActive(false);
        Duck1FlowchartNight.SetActive(false);
        interact = false;
        inGame = false;
        glassesValue = PlayerPrefs.GetInt("glasses");
        ControlQuest();

        if(questManager.state == "night")
        {
            GameObject carroGiochi = GameObject.FindGameObjectWithTag("MiniGame");
            carroGiochi.GetComponent<MiniGame>().enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (state == "sit")
        {
            anim.SetBool("sit", true);
        }
        else
            anim.SetBool("sit", false);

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
        if (talking == false)
        {
            if (Input.GetMouseButtonDown(1) && interact == true && inGame == false)
            {
                interactPanel.SetActive(false);
                talking = true;
                Talking();
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            interactPanel.SetActive(true);
            interact = true;
        }        
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            interactPanel.SetActive(false);
            interact = false;
        }
    }

    void Talking()
    {
        if (questManager.state == "day")
        {
            Duck1Flowchart.SetActive(true);
            Duck1FlowchartNight.SetActive(false);
            mainCam.GetComponent<Animator>().SetBool("cam1", true);
        }
        if (questManager.state == "night")
        {
            Duck1Flowchart.SetActive(false);
            Duck1FlowchartNight.SetActive(true);
            mainCam.GetComponent<Animator>().SetBool("cam6", true);
        }
        playerInput.enabled = false;
        FreezePosition();

    }
    public void EndTalking()
    {
        talking = false;
        inGame = false;
        playerInput.enabled = true;
        
        Duck1Flowchart.SetActive(false);
        Duck1FlowchartNight.SetActive(false);
        StopFreezePosition();
        gameManager.CursorOff();
        mainCam.GetComponent<Animator>().SetBool("cam1", false);
        mainCam.GetComponent<Animator>().SetBool("cam6", false);
        mainCam.GetComponent<Animator>().SetBool("game", false);
        if(questManager.state == "night")
        {
            GameObject minigame = GameObject.FindGameObjectWithTag("MiniGame");
            minigame.GetComponent<MiniGame>().enabled = false;
        }
        billyFlow.SetBooleanVariable("talking", false);
        billyFlow2.SetBooleanVariable("talking", false);
        billyFlow3.SetBooleanVariable("talking", false);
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

    //-----Animation---
    public void TalkAnim()
    {
        anim.SetTrigger("talk");
    }
    public void SitAnim()
    {
        anim.SetBool("sit", true);
    }
    public void StandAnim()
    {
        anim.SetBool("sit", false);
    }
    public void HappyAnim()
    {
        anim.SetTrigger("happy");
    }
    //---------------
    public void QuestComplete()
    {
        if (PlayerPrefs.GetInt("glasses") == 3)
        {
            billyFlow.SetBooleanVariable("allDone1", true);
        }
    }
    public void ControlQuest()
    {
        if (PlayerPrefs.GetInt("glasses") == 1)
        {
            billyFlow.SetBooleanVariable("questAccepted", true);
        }
        else if (PlayerPrefs.GetInt("glasses") == 2)
        {
            billyFlow.SetBooleanVariable("questAccepted", true);
            billyFlow.SetBooleanVariable("glassesDone", true);
        }
        else if (PlayerPrefs.GetInt("glasses") == 3)
        {
            billyFlow.SetBooleanVariable("allDone1", true);
        }
    }

    // MINIGAME

    public void ChangeCamera()
    {
        mainCam.GetComponent<Animator>().SetBool("game", true);
    }
    public void StartGame()
    {
        inGame = true;
        gamePanel.SetActive(true);
        playerPanel.SetActive(false);
        gameManager.CursorOn();
        GameObject carroGiochi = GameObject.FindGameObjectWithTag("MiniGame");
        carroGiochi.GetComponent<MiniGame>().enabled = true;
    }
}
