using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Fungus;

public class SnowyGate : MonoBehaviour
{
    [Header("GameObjects")]
    private GameObject player;
    public GameObject TpCamera;
    public GameObject GateCamera;
    public GameObject sphereToFind;
    public GameObject missingSphere;
    public GameObject particle;
    private GameObject soundtrack;

    [Header("UI")]
    public GameObject infoPanel;
    public Text infoText;
    public Text questText;

    [Header("Audio")]
    public AudioClip tensionSound;
    public AudioClip sphereSound;
    public AudioClip fireSound;
    public AudioClip confirm;
    public AudioClip buzzer;
    public AudioClip gateSound;

    private Animator anim;
    private AudioSource audioSource;
    public AudioSource effectSound;

    PlayerInput playerInput;
    public Flowchart tomFlowchart;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerInput = player.GetComponent<PlayerInput>();
        audioSource = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();
        soundtrack = GameObject.FindGameObjectWithTag("Soundtrack");

        sphereToFind.SetActive(false);
        missingSphere.SetActive(false);
        particle.SetActive(false);
        infoPanel.SetActive(false);
        PlayerPrefs.SetInt("snowyGate", 0);
        tomFlowchart.SetBooleanVariable("sphere", false);
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (PlayerPrefs.GetInt("snowyGate") == 0)
        {
            questText.text = "Quest : ???";
        }
        if (PlayerPrefs.GetInt("snowyGate") == 1)
        {
            questText.text = "Find the missing sphere";
        }
        if (PlayerPrefs.GetInt("snowyGate") == 2)
        {
            questText.text = "Insert the sphere on the gate";
        }
        if (PlayerPrefs.GetInt("snowyGate") == 3)
        {
            questText.text = "Quest Completed";
            questText.color = Color.green;
            questText.GetComponent<Shadow>().effectColor = Color.black;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if(PlayerPrefs.GetInt("snowyGate") == 0)
            {
                StartCoroutine(FirstLook());
            }
            if(PlayerPrefs.GetInt("snowyGate") == 1)
            {
                StartCoroutine(SecondLook());
            }
            if(PlayerPrefs.GetInt("snowyGate") == 2)
            {
                StartCoroutine(ThirdLook());
            }
            if(PlayerPrefs.GetInt("snowyGate") == 3)
            {
                this.enabled = false;
            }
        }
    }
    IEnumerator FirstLook()
    {
        playerInput.StopMovement();
        playerInput.enabled = false;
        soundtrack.GetComponent<AudioSource>().volume = 0.5f;
        yield return new WaitForSeconds(1f);
        TpCamera.GetComponent<Animator>().SetBool("gate", true);
        effectSound.PlayOneShot(tensionSound, 1f);
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(true);
        audioSource.PlayOneShot(confirm, 1f);
        infoText.text = "Find the missing sphere!";
        sphereToFind.SetActive(true);
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(false);
        PlayerPrefs.SetInt("snowyGate", 1);
        yield return new WaitForSeconds(1f);
        TpCamera.GetComponent<Animator>().SetBool("gate", false);
        soundtrack.GetComponent<AudioSource>().volume = 1f;
        playerInput.PlayMovement();
        playerInput.enabled = true;
    }

    IEnumerator SecondLook()
    {
        infoPanel.SetActive(true);
        audioSource.PlayOneShot(buzzer, 1f);
        infoText.text = "Something is missing";
        yield return new WaitForSeconds(1f);
        infoPanel.SetActive(false);
    }
    IEnumerator ThirdLook()
    {
        playerInput.StopMovement();
        playerInput.enabled = false;
        soundtrack.GetComponent<AudioSource>().volume = 0.5f;
        yield return new WaitForSeconds(1f);
        TpCamera.GetComponent<Animator>().SetBool("gate", true);
        yield return new WaitForSeconds(1f);
        missingSphere.SetActive(true);
        audioSource.PlayOneShot(sphereSound, 1f);
        yield return new WaitForSeconds(1f);
        particle.SetActive(true);
        audioSource.PlayOneShot(fireSound, 1f);
        yield return new WaitForSeconds(1f);
        GateCamera.GetComponent<Animator>().SetTrigger("complete");
        yield return new WaitForSeconds(0.5f);
        anim.SetBool("open", true);
        audioSource.PlayOneShot(gateSound, 1f);
        yield return new WaitForSeconds(3f);
        soundtrack.GetComponent<AudioSource>().volume = 1f;
        infoPanel.SetActive(true);
        audioSource.PlayOneShot(confirm, 1f);
        infoText.text = "The Gate is Open!";
        tomFlowchart.SetBooleanVariable("sphere", true);
        yield return new WaitForSeconds(1f);
        infoPanel.SetActive(false);
        TpCamera.GetComponent<Animator>().SetBool("gate", false);
        PlayerPrefs.SetInt("snowyGate", 3);
        yield return new WaitForSeconds(0.5f);
        playerInput.PlayMovement();
        playerInput.enabled = true;
    }
}
