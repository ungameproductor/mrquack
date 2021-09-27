using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Fungus;

public class GhostQuack : MonoBehaviour
{
    private GameObject player;
    private PlayerInput playerInput;
    private GameManager gameManager;
    private Animator anim;
    private AudioSource audioSource;
    private GameObject mainCam;
    private ParticleSystem[] ps;

    [Header("Panel")]
    public GameObject flowchart;
    public GameObject interactPanel;
    public Text questText;

    [Header("Var")]
    public bool talking;
    public bool interact;
    [SerializeField] private float dissolveSpeed;
    [SerializeField] private float assolveSpeed;

    [Header("GameObjects")]
    public GameObject goldenKey;
    public GameObject cryptKey;
    public GameObject appearPS;
    public ParticleSystem orbsPS;

    public AudioClip collectSound;
    public AudioClip particleSound;
    public Flowchart ghostFlowchart;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        playerInput = player.GetComponent<PlayerInput>();
        mainCam = GameObject.FindGameObjectWithTag("MainCamera");
        audioSource = GetComponent<AudioSource>();
        anim = gameObject.GetComponent<Animator>();
        ps = appearPS.GetComponentsInChildren<ParticleSystem>();
        flowchart.SetActive(false);
        interact = false;
        goldenKey.SetActive(false);
        cryptKey.SetActive(false);
        orbsPS.Play();
        questText.text = "Quest: ???".ToString();
    }

    // Update is called once per frame
    void Update()
    {
        if(interact == true)
        {
            Assolve();
        }
        else
        {
            Dissolve();
        }

        if(ghostFlowchart.GetBooleanVariable("questAccepted")== true && ghostFlowchart.GetBooleanVariable("Done")==false)
        {
            QuestSkeleton();
        }
    }
    private void OnMouseOver()
    {
        if (talking == false)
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
        if (other.gameObject.CompareTag("Player") && interact == false)
        {
            interactPanel.SetActive(true);
            interact = true;
            PlayParticles();
            anim.SetBool("contact", false);
            anim.SetTrigger("appear");
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            interactPanel.SetActive(false);
            interact = false;
            PlayParticles();
            anim.SetTrigger("appear");
        }
    }
    void Talking()
    {
        anim.SetBool("contact", true);
        flowchart.SetActive(true);
        playerInput.StopMovement();
        mainCam.GetComponent<Animator>().SetBool("ghostCam", true);
        gameManager.CursorOn();
    }
    public void EndTalking()
    {
        talking = false;
        playerInput.PlayMovement();
        flowchart.SetActive(false);
        mainCam.GetComponent<Animator>().SetBool("ghostCam", false);
        gameManager.CursorOff();
    }
    private void Dissolve()
    {
        SkinnedMeshRenderer[] meshs = this.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
        foreach (SkinnedMeshRenderer mesh in meshs)
        {
            Material mate = mesh.GetComponent<SkinnedMeshRenderer>().material;
            mate.SetFloat("_Cutoff", Mathf.MoveTowards(mate.GetFloat("_Cutoff"), 1f, dissolveSpeed * Time.deltaTime));
        }
    }
    private void Assolve()
    {
        SkinnedMeshRenderer[] meshs = this.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
        foreach (SkinnedMeshRenderer mesh in meshs)
        {
            Material mate = mesh.GetComponent<SkinnedMeshRenderer>().material;
            mate.SetFloat("_Cutoff", Mathf.MoveTowards(mate.GetFloat("_Cutoff"), 0f, assolveSpeed * Time.deltaTime));
        }
    }
    public void PlayParticles()
    {
        audioSource.PlayOneShot(particleSound,1);
        foreach (ParticleSystem part in ps)
        {
            part.Play();
        }
    }
    public void GoldenKey()
    {
        audioSource.PlayOneShot(collectSound, 1f);
        goldenKey.SetActive(true);
    }
    public void CryptKey()
    {
        QuestComplete();
        audioSource.PlayOneShot(collectSound, 1f);
        cryptKey.SetActive(true);
    }
    private void QuestSkeleton()
    {
        questText.text = "Quest: Skeleton Killed " + ghostFlowchart.GetIntegerVariable("skeleton").ToString() + "/3";
    }
    public void QuestComplete()
    {
        questText.text = "Quest Completed".ToString();
        questText.color = Color.green;
        questText.GetComponent<Shadow>().effectColor = Color.black;
    }
}
