using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class BeachQuest : MonoBehaviour
{
    [Header("UI")]
    public GameObject infoPanel;
    public Text infoText;

    [Header("Sound")]
    private AudioSource audioSource;
    public AudioSource effectAudiosource;
    public AudioClip beachSoundtrack;
    public AudioClip bossSoundtrack;
    public AudioClip dustSound;

    [Header("GameObjects")]
    public GameObject crab;
    public GameObject gameobjectSoundtrack;
    public GameObject mainCam;
    public GameObject dust;
    public GameObject wall;

    [Header("var")]
    public bool interact;
    public bool end;
    public int soundInteger;

    private BoxCollider boxCollider;
    private Animator camAnim;
    private GameObject player;
    private PlayerInput playerInput;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerInput = player.GetComponent<PlayerInput>();
        audioSource = gameobjectSoundtrack.GetComponent<AudioSource>();
        boxCollider = this.gameObject.GetComponent<BoxCollider>();
        wall.SetActive(true);
        wall.GetComponent<Animator>().SetBool("up", false);
        crab.SetActive(false);
        camAnim = mainCam.GetComponent<Animator>();
        interact = false;
        end = false;
        soundInteger = 0;
    }

    // Update is called once per frame
    private void Update()
    {
        if (soundInteger == 1)
        {
            ChangeSound();
        }
        if(soundInteger == 2)
        {
            ChangeSound();
        }

        if (crab.activeInHierarchy)
        {
            if (crab.GetComponent<BossCrab>().killed == true && interact == true && end == false)
            {
                end = true;
                StartCoroutine(EndBattle());
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player" && interact == false)
        {
            interact = true;
            StartCoroutine(Scene());
        }
    }
    private void ChangeSound()
    {
        if (audioSource.volume > 0f || soundInteger == 1)
        {
            audioSource.volume = Mathf.MoveTowards(audioSource.volume, 0, Time.deltaTime);
        }
        if (audioSource.volume <= 0.2f || soundInteger == 2)
        {
            audioSource.volume = Mathf.MoveTowards(audioSource.volume, 1, 5 * Time.deltaTime);
        }
    }
    IEnumerator Scene()
    {
        playerInput.StopMovement();
        soundInteger = 1;
        yield return new WaitForSeconds(1f);
        camAnim.SetBool("boss", true);
        audioSource.clip = bossSoundtrack;
        audioSource.Play();
        soundInteger = 2;
        yield return new WaitForSeconds(2f);
        Instantiate(dust, crab.transform.position, Quaternion.identity);
        effectAudiosource.PlayOneShot(dustSound, 1f);
        yield return new WaitForSeconds(0.8f);
        crab.SetActive(true);
        infoPanel.SetActive(true);
        infoText.text = "A giant crab is appear!";
        yield return new WaitForSeconds(1f);
        soundInteger = 0;
        crab.GetComponent<Animator>().SetTrigger("attack");
        yield return new WaitForSeconds(1.5f);
        infoPanel.SetActive(false);
        wall.GetComponent<Animator>().SetBool("up", true);
        effectAudiosource.PlayOneShot(dustSound, 1f);
        yield return new WaitForSeconds(2f);
        camAnim.SetBool("boss", false);
        yield return new WaitForSeconds(1f);
        playerInput.PlayMovement();
    }
    IEnumerator EndBattle()
    {
        infoPanel.SetActive(true);
        infoText.text = "You Win!";
        playerInput.StopMovement();
        player.GetComponent<Animator>().SetTrigger("happy");
        yield return new WaitForSeconds(2f);
        playerInput.PlayMovement();
        infoPanel.SetActive(false);
        soundInteger = 1;
        yield return new WaitForSeconds(1.5f);
        audioSource.clip = beachSoundtrack;
        audioSource.Play();
        soundInteger = 2;
        yield return new WaitForSeconds(3f);
        soundInteger = 0;
        Destroy(gameObject);
    }
}
