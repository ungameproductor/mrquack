using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LabyrinthQuest : MonoBehaviour
{

    [Header("GameObjects")]
    private GameObject TPCam;
    public GameObject fire;
    public GameObject waterEffect;
    public GameObject waterBottle;
    private GameObject player;

    [Header("Variables")]
    public bool contact;
    public int state;
    public AudioClip confirm;

    [Header("UI")]
    public GameObject infoPanel;
    public GameObject interactPanel;
    public Text infotext;
    public Text interactText;
    public Text questText;

    private AudioSource audioSource;
    private Animator animCam;
    private PlayerInput playerInput;
    private GameManager gameManager;

    // Start is called before the first frame update
    void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        TPCam = GameObject.FindGameObjectWithTag("MainCamera");
        animCam = TPCam.GetComponent<Animator>();
        playerInput = player.GetComponent<PlayerInput>();
        audioSource = GetComponent<AudioSource>();
        questText.text = "Quest: ???";
    }
    private void Start()
    {
        waterBottle.SetActive(false);
        infoPanel.SetActive(false);
        interactPanel.SetActive(false);
        state = 0;
        SaveState(0);
        LoadState();
        PlayFire();
    }

    private void LoadState()
    {
        state = PlayerPrefs.GetInt("labyrinth");
    }
    private void SaveState(int i)
    {
        PlayerPrefs.SetInt("labyrinth", i);
    }
    private void PlayFire()
    {
        ParticleSystem[] pss = fire.GetComponentsInChildren<ParticleSystem>();
        foreach (ParticleSystem ps in pss)
        {
            ps.Play();
        }
    }
    private void StopFire()
    {
        ParticleSystem[] pss = fire.GetComponentsInChildren<ParticleSystem>();
        foreach(ParticleSystem ps in pss)
        {
            ps.Stop();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        LoadState();
        if(other.gameObject.CompareTag("Player") && contact == false && state == 0)
        {
            contact = true;
            StartCoroutine(FirstQuest());
        }
        if (other.gameObject.CompareTag("Player") && contact == false && state == 1)
        {
            contact = true;
            Interact();
        }
        if (other.gameObject.CompareTag("Player") && contact == false && state == 2)
        {
            contact = true;
            StartCoroutine(EndQuest());
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && (state != 2 || state != 3))
        {
            contact = false;
            NoInteract();
        }
    }

    IEnumerator FirstQuest()
    {
        playerInput.StopMovement();
        yield return new WaitForSeconds(0.2f);
        animCam.SetBool("fire", true);
        yield return new WaitForSeconds(1);
        infoPanel.SetActive(true);
        audioSource.PlayOneShot(confirm, 1f);
        infotext.text = "Find a way to put out the fire";
        SaveState(1);
        LoadState();
        waterBottle.SetActive(true);
        questText.text = "Quest: Put out the fire";
        yield return new WaitForSeconds(2);
        infoPanel.SetActive(false);
        animCam.SetBool("fire", false);
        yield return new WaitForSeconds(1.5f);
        playerInput.PlayMovement();
    }
    private void Interact()
    {
        interactPanel.SetActive(true);
        interactText.text = "Find a way to put out the fire";
    }
    private void NoInteract()
    {
        interactPanel.SetActive(false);
    }

    IEnumerator EndQuest()
    {
        playerInput.StopMovement();
        yield return new WaitForSeconds(0.2f);
        animCam.SetBool("fire", true);
        yield return new WaitForSeconds(1);
        Instantiate(waterEffect, transform.position, Quaternion.identity);
        yield return new WaitForSeconds(0.5f);
        StopFire();
        yield return new WaitForSeconds(0.5f);
        infoPanel.SetActive(true);
        audioSource.PlayOneShot(confirm, 1f);
        infotext.text = "You put out the fire";
        questText.text = "Quest: Completed";
        questText.color = Color.green;
        questText.GetComponent<Shadow>().effectColor = Color.black;
        yield return new WaitForSeconds(2);
        animCam.SetBool("fire", false);
        SaveState(3);
        LoadState();
        fire.SetActive(false);
        yield return new WaitForSeconds(1.5f);
        playerInput.PlayMovement();
    }
}
