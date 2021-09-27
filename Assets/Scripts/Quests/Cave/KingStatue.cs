using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Fungus;

public class KingStatue : MonoBehaviour
{
    private Animator anim;
    private GameManager gameManager;

    [Header("UI")]
    public GameObject interactPanel;
    public Flowchart kingFlowchart;
    public GameObject infoPanel;
    public Text infoText;
    public Text questText;

    [Header("Gameobject")]
    public ParticleSystem ps;
    public GameObject ps2;
    public GameObject rubino;
    public GameObject rubinoOnStatue;
    public GameObject bridgeRight;
    public GameObject bridgeLeft;
    private GameObject TpCamera;
    public GameObject StatueCam;

    [Header("Other")]
    private AudioSource audioSource;
    public AudioClip dustClip;
    public AudioClip rubinoClip;
    public AudioClip confirmClip;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        TpCamera = GameObject.FindGameObjectWithTag("MainCamera");
        audioSource = GetComponent<AudioSource>();
        anim = GetComponentInChildren<Animator>();
        bridgeLeft.SetActive(false);
        bridgeRight.SetActive(false);
        rubinoOnStatue.SetActive(false);
        rubino.SetActive(false);
        ps2.SetActive(false);
        PlayerPrefs.SetInt("rubino", 0);
        questText.text = "Quest:???";
        RestartVarFlowchart();
    }

    private void RestartVarFlowchart()
    {
        kingFlowchart.SetBooleanVariable("rubino", false);
        kingFlowchart.SetBooleanVariable("done", false);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            interactPanel.SetActive(true);
            kingFlowchart.SetBooleanVariable("interact", true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            interactPanel.SetActive(false);
            kingFlowchart.SetBooleanVariable("interact", false);
        }
    }

    public void CloseInteractPanel()
    {
        interactPanel.SetActive(false);
    }
    public void TurnRight()
    {
        StartCoroutine(Right());
    }
    IEnumerator Right()
    {
        gameManager.DisablePlayerInputs();
        Animator animCam = TpCamera.GetComponent<Animator>();
        animCam.SetBool("statue", true);
        anim.SetBool("right", true);
        audioSource.PlayOneShot(dustClip);
        ps.Play();
        yield return new WaitForSeconds(2f);
        Animator statueAnimCam = StatueCam.GetComponent<Animator>();
        statueAnimCam.SetBool("right", true);
        bridgeRight.SetActive(true);
        bridgeLeft.SetActive(false);
        yield return new WaitForSeconds(5f);
        statueAnimCam.SetBool("right", false);
        anim.SetBool("right", false);
        audioSource.PlayOneShot(dustClip);
        ps.Play();
        yield return new WaitForSeconds(4f);
        animCam.SetBool("statue", false);
        gameManager.EnablePlayerInputs();
    }
    public void TurnLeft()
    {
        StartCoroutine(Left());
    }
    IEnumerator Left()
    {
        gameManager.DisablePlayerInputs();
        Animator animCam = TpCamera.GetComponent<Animator>();
        animCam.SetBool("statue", true);
        anim.SetBool("left", true);
        audioSource.PlayOneShot(dustClip);
        ps.Play();
        yield return new WaitForSeconds(2f);
        Animator statueAnimCam = StatueCam.GetComponent<Animator>();
        statueAnimCam.SetBool("left", true);
        bridgeLeft.SetActive(true);
        bridgeRight.SetActive(false);
        yield return new WaitForSeconds(5f);
        statueAnimCam.SetBool("left", false);
        anim.SetBool("left", false);
        audioSource.PlayOneShot(dustClip);
        ps.Play();
        yield return new WaitForSeconds(4f);
        animCam.SetBool("statue", false);
        gameManager.EnablePlayerInputs();
    }

    public void CameraOnStatue()
    {
        Animator animCam = TpCamera.GetComponent<Animator>();
        animCam.SetBool("statue", true);
    }
    public void CameraOnPlayer()
    {
        Animator animCam = TpCamera.GetComponent<Animator>();
        animCam.SetBool("statue", false);
    }
    public void FindRubino()
    {
        StartCoroutine(FindRuby());
    }
    IEnumerator FindRuby()
    {
        infoPanel.SetActive(true);
        rubino.SetActive(true);
        infoText.text = "Find the missing Ruby";
        audioSource.PlayOneShot(confirmClip, 1f);
        questText.text = "Quest: Find the missing Ruby";
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(false);
    }
    public void Rubino()
    {
        if(PlayerPrefs.GetInt("rubino")==1)
            StartCoroutine(RubinoTornato());
    }
    IEnumerator RubinoTornato()
    {
        rubinoOnStatue.SetActive(true);
        yield return new WaitForSeconds(1f);
        audioSource.PlayOneShot(dustClip);
        ps2.SetActive(true);
        PlayerPrefs.SetInt("rubino", 2);
        infoPanel.SetActive(true);
        infoText.text = "King statue activated!";
        audioSource.PlayOneShot(confirmClip, 1f);
        questText.text = "Quest: Completed";
        questText.color = Color.green;
        questText.GetComponent<Shadow>().effectColor = Color.black;
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(false);
    }
}
