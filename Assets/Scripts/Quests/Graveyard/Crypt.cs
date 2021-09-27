using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Crypt : MonoBehaviour
{
    [Header("Variables")]
    public bool trigger;

    [Header("UI")]
    public GameObject infoPanel;
    public Text infoText;

    [Header("Particles, Emission and Object")]
    public GameObject psSand;
    public GameObject tpCam;
    public GameObject cryptCam;

    [Header("Audio")]
    private AudioSource audioSource;
    private AudioSource soundtrack;
    public AudioClip infoSound;
    public AudioClip quake;

    private Animator anim;
    private Animator animCryptCam;
    private GameObject player;
    private PlayerInput playerInput;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        audioSource = GetComponent<AudioSource>();
        playerInput = player.GetComponent<PlayerInput>();
        soundtrack = GameObject.FindGameObjectWithTag("Soundtrack").GetComponent<AudioSource>();
        anim = GetComponent<Animator>();
        animCryptCam = cryptCam.GetComponent<Animator>();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && trigger == false)
        {
            StartCoroutine(Scene());
        }
    }

    IEnumerator Scene()
    {
        trigger = true;
        playerInput.StopMovement();
        soundtrack.volume = 0.4f;
        yield return new WaitForSeconds(1f);
        tpCam.GetComponent<Animator>().SetBool("cryptCam", true);
        yield return new WaitForSeconds(1f);
        audioSource.PlayOneShot(quake, 1f);
        animCryptCam.SetBool("move", true);
        anim.SetTrigger("up");
        yield return new WaitForSeconds(6f);
        animCryptCam.SetBool("move", false);
        audioSource.PlayOneShot(infoSound, 1f);
        infoPanel.SetActive(true);
        infoText.text = "The crypt emerged from the ground";
        yield return new WaitForSeconds(2f);
        tpCam.GetComponent<Animator>().SetBool("cryptCam", false);
        infoPanel.SetActive(false);
        soundtrack.volume = 0.8f;
        yield return new WaitForSeconds(2f);
        playerInput.PlayMovement();
        this.gameObject.GetComponent<BoxCollider>().enabled = false;
    }

    public void PlaySand()
    {
        ParticleSystem[] particles = psSand.GetComponentsInChildren<ParticleSystem>();
        foreach (ParticleSystem part in particles)
        {
            if (part.isStopped)
                part.Play();
            else
                part.Stop();
        }
    }

}
