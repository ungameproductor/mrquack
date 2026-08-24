using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Fungus;

public class Duck2 : MonoBehaviour
{
    private GameObject player;
    private PlayerInput playerInput;
    private GameManager gameManager;
    private Animator anim;
    private AudioSource audioSource;
    private GameObject mainCam;

    [Header("Panel")]
    public GameObject DanFlowchart, DanFlowchartNight;
    public GameObject interactPanel;
    public GameObject levelPanel;

    public Flowchart danFlowDay, danFlowNight,danFlowFinal;
    [Header("Other")]
    public AudioClip sound;
    public bool talking;
    public bool interact;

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
        DanFlowchart.SetActive(false);
        DanFlowchartNight.SetActive(false);
        interact = false;
        SitAnim();
        danFlowDay.SetBooleanVariable("talking", false);
        danFlowNight.SetBooleanVariable("talking", false);
    }

    // Update is called once per frame
    void Update()
    {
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
            DanFlowchart.SetActive(true);
            DanFlowchartNight.SetActive(false);
        }
        if (questManager.state == "night")
        {
            DanFlowchart.SetActive(false);
            DanFlowchartNight.SetActive(true);
        }
        playerInput.enabled = false;
        FreezePosition();
        mainCam.GetComponent<Animator>().SetBool("cam3", true);
    }
    public void EndTalking()
    {
        talking = false;
        playerInput.enabled = true;
        DanFlowchart.SetActive(false);
        DanFlowchartNight.SetActive(false);
        StopFreezePosition();
        mainCam.GetComponent<Animator>().SetBool("cam3", false);

        danFlowDay.SetBooleanVariable("talking", false);
        danFlowNight.SetBooleanVariable("talking", false);
        danFlowFinal.SetBooleanVariable("talking", false);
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
    public void OpenLevelPanel()
    {
        gameManager.CursorOn();
        levelPanel.SetActive(true);
    }
    public void CloseLevelPanel()
    {
        StartCoroutine(WaitAndDeleteLevelPanel());
    }
    IEnumerator WaitAndDeleteLevelPanel()
    {
        gameManager.CursorOff();
        levelPanel.GetComponent<Animator>().SetTrigger("close");
        EndTalking();
        gameManager.EnablePlayerInputs();
        yield return new WaitForSeconds(3);
        levelPanel.SetActive(false);
    }
}
