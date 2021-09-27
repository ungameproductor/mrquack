using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Cinemachine;

public class ChangeCamAndOpenGate : MonoBehaviour
{
    [Header("Variables")]
    public bool newCam;
    public bool newPS;
    public bool newPlayerpref;
    public bool newInfo;
    public bool contact;
    public string varCamera;
    public string tagCamera;
    public string varAnimator;
    public string namePlayerpref;
    public float timeBeetweenAction;
    public int intPlayerpref;

    [Header("Components")]
    private Animator anim;
    private AudioSource audioSource;
    private GameObject mainCam;
    private AudioSource soundtrack;
    private GameObject player;
    private PlayerInput playerInput;
    public GameObject PS;
    public AudioClip clip;

    [Header("UI")]
    public GameObject infoPanel;
    public Text infoText;
    public string textForInfo;

    void Awake()
    {
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        mainCam = GameObject.FindGameObjectWithTag(tagCamera);
        soundtrack = GameObject.FindGameObjectWithTag("Soundtrack").GetComponent<AudioSource>();  // Il go della musica deve avere il TAG "Soundtrack"
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();    // Il go del giocatore deve avere il TAG "Player"
    }
    private void Start()
    {
        contact = false;
        if (newPS)
        {
            PS.SetActive(false);
        }
        if (newPlayerpref)
        {
            PlayerPrefs.SetInt(namePlayerpref, 0);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && contact == false)
        {
            if (!newPlayerpref)
            {
                StartCoroutine(TriggerOn());
            }
            else if (newPlayerpref)
            {
                if(intPlayerpref == PlayerPrefs.GetInt(namePlayerpref))
                {
                    StartCoroutine(TriggerOn());
                }
                else
                {
                    StartCoroutine(InfoPanel());
                }
            }
        }
    }
    IEnumerator TriggerOn()
    {
        playerInput.StopMovement();
        if (newCam)
        {
            Animator animCam = mainCam.GetComponent<Animator>();
            animCam.SetBool(varCamera, true);
        }
        soundtrack.volume = 0.5f;
        yield return new WaitForSeconds(timeBeetweenAction);
        anim.SetBool(varAnimator, true);
        audioSource.PlayOneShot(clip, 1f);
        yield return new WaitForSeconds(0.5f);
        if (newInfo)
        {
            infoPanel.SetActive(true);
            infoText.text = "The Gate is Open!";
        }
        if (newPS)
        {
            PS.SetActive(true);
        }
        yield return new WaitForSeconds(timeBeetweenAction);
        if(newInfo)
            infoPanel.SetActive(false);
        if(newCam)
        {
            Animator animCam = mainCam.GetComponent<Animator>();
            animCam.SetBool(varCamera, false);
        }
        soundtrack.volume = 1f;
        yield return new WaitForSeconds(1);
        playerInput.PlayMovement();
        contact = true;
    }

    IEnumerator InfoPanel()
    {
        contact = true;
        infoPanel.SetActive(true);
        infoText.text = textForInfo.ToString();
        yield return new WaitForSeconds(2);
        infoPanel.SetActive(false);
        yield return new WaitForSeconds(5);
        contact = false;
    }
}
