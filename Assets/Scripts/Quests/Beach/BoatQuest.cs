using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Fungus;

public class BoatQuest : MonoBehaviour
{
    [Header("GameObject")]
    private GameObject player;
    public GameObject boat1, boat2;
    public GameObject beachPoint;
    public GameObject paradisePoint;
    public GameObject TpCamera;
    public GameObject psBoat;
    public GameObject fuel;

    [Header("Sound")]
    private AudioSource audioSource;
    private AudioSource boatAudioSource;
    private AudioSource boat2AudioSource;
    public AudioClip infoSound;
    public AudioClip engineSound;

    [Header("UI")]
    public GameObject infoPanel;
    public GameObject interactPanel;
    public Text infoText;
    public Text questText;
    public Flowchart boatFlowchart;
    public Flowchart boatFlowchart2;
    public Material skybox1;
    public Material skybox2;

    [Header("Variables")]
    public int boatQuest;
    public bool trigger;
    public bool teleport1, teleport2;
    PlayerInput playerInput;
    GameManager gameManager;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        playerInput = player.GetComponent<PlayerInput>();
        audioSource = GetComponent<AudioSource>();
        PlayerPrefs.SetInt("boatQuest", 0);
    }
    // Start is called before the first frame update
    void Start()
    {
        boatAudioSource = boat1.GetComponent<AudioSource>();
        boatAudioSource.Stop();
        boat2AudioSource = boat2.GetComponent<AudioSource>();
        boat2AudioSource.Stop();
        skybox1 = RenderSettings.skybox;
        psBoat.SetActive(false);
        fuel.SetActive(false);
        boat2.SetActive(false);
        infoPanel.SetActive(false);
        EndTalking();
        CameraPlayer();
        questText.text = "Quest: ???".ToString();
    }

    public void LateUpdate()
    {
        if (teleport1)
        {
            player.transform.position = beachPoint.transform.position;
            player.transform.rotation = beachPoint.transform.rotation;
        }

        if (teleport2)
        {
            player.transform.position = paradisePoint.transform.position; 
            player.transform.rotation = paradisePoint.transform.rotation;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && boatQuest < 2 && trigger == false)
        {
            trigger = true;
        }
        if (other.gameObject.CompareTag("Player") && trigger == true && boatQuest < 2)
        {
            StartCoroutine(QuestInteraction());
        }
        else if (other.gameObject.CompareTag("Player") && boatQuest >= 2)
        {
            interactPanel.SetActive(true);
            boatFlowchart.SetBooleanVariable("interact1", true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        interactPanel.SetActive(false);
        boatFlowchart.SetBooleanVariable("interact1", false);
    }

    IEnumerator QuestInteraction()
    {
        boatQuest = PlayerPrefs.GetInt("boatQuest");
        if(boatQuest == 0)
        {
            infoPanel.SetActive(true);
            audioSource.PlayOneShot(infoSound,1f);
            infoText.text = "You need fuel to use the boat!".ToString();
            if (fuel.activeInHierarchy == false)
            {
                fuel.SetActive(true);
            }
        }
        else if (boatQuest == 1)
        {
            playerInput.StopMovement();
            yield return new WaitForSeconds(1);
            TpCamera.GetComponent<Animator>().SetBool("boat", true);
            yield return new WaitForSeconds(1);
            infoPanel.SetActive(true);
            audioSource.PlayOneShot(infoSound, 1f);
            infoText.text = "The fuel of the boat is full!".ToString();
            boatAudioSource.Play();
            psBoat.SetActive(true);
            boatQuest = 2;
            yield return new WaitForSeconds(2);
            infoPanel.SetActive(true);
            infoText.text = "Now you can use the boat".ToString();
            QuestComplete();
            TpCamera.GetComponent<Animator>().SetBool("boat", false);
            PlayerPrefs.SetInt("boatQuest", boatQuest);
            playerInput.PlayMovement();
        }
        yield return new WaitForSeconds(2);
        infoPanel.SetActive(false);
        trigger = false;
    }

    public void BoatInteraction()
    {
        interactPanel.SetActive(false);
        playerInput.StopMovement();
    }
    public void EndTalking()
    {
        boatFlowchart.SetBooleanVariable("interact1", false);
        boatFlowchart2.SetBooleanVariable("interact", false);
        playerInput.PlayMovement();
        teleport1 = false;
        teleport2 = false;
    }
    public void CameraBoat()
    {
        TpCamera.GetComponent<Animator>().SetBool("boat", true);
        TpCamera.GetComponent<Animator>().SetBool("boat2", false);
    }
    public void CameraPlayer()
    {
        TpCamera.GetComponent<Animator>().SetBool("boat", false);
        TpCamera.GetComponent<Animator>().SetBool("boat2", false);
    }
    public void CameraBoat2()
    {
        TpCamera.GetComponent<Animator>().SetBool("boat2", true);
        TpCamera.GetComponent<Animator>().SetBool("boat", false);
    }
    public void ChangeBoat()
    {
        if (boat1.activeInHierarchy)
        {
            boat1.SetActive(false);
            boat2.SetActive(true);
        }
        else if (boat2.activeInHierarchy)
        {
            boat1.SetActive(true);
            boat2.SetActive(false);
        }
    }
    public void Yes()
    {
        StartCoroutine(YesBoat());
    }
    IEnumerator YesBoat()
    {
        audioSource.PlayOneShot(engineSound, 1f);
        Animator anim1 = boat1.GetComponent<Animator>();
        anim1.SetBool("go", true);
        gameManager.FadeIn();
        yield return new WaitForSeconds(1);
        boatAudioSource.Play();
        yield return new WaitForSeconds(1);
        teleport1 = true;
        anim1.SetBool("go", false);
        ChangeBoat();
        CameraPlayer();
        ChangeSkybox();
        yield return new WaitForSeconds(2.2f);
        gameManager.FadeOut();
        yield return new WaitForSeconds(1f);
        EndTalking();
    }
    public void Yes2()
    {
        StartCoroutine(Yes2Boat());
    }
    IEnumerator Yes2Boat()
    {
        audioSource.PlayOneShot(engineSound, 1f);
        Animator anim2 = boat2.GetComponent<Animator>();
        anim2.SetBool("go", true);
        gameManager.FadeIn();
        yield return new WaitForSeconds(1);
        boat2AudioSource.Play();
        yield return new WaitForSeconds(1);
        teleport2 = true;
        anim2.SetBool("go", false);
        ChangeBoat();
        CameraPlayer();
        ChangeSkybox();
        yield return new WaitForSeconds(2.2f);
        gameManager.FadeOut();
        yield return new WaitForSeconds(1f);
        EndTalking();
    }

    private void QuestComplete()
    {
        questText.text = "Quest Completed";
        questText.color = Color.green;
        questText.GetComponent<Shadow>().effectColor = Color.black;
    }

    public void ChangeSkybox()
    {
        if(RenderSettings.skybox == skybox1)
        {
            RenderSettings.skybox = skybox2;
        }
        else
            RenderSettings.skybox = skybox1;
    }
}
