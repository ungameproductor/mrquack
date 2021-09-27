using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SwampQuest : MonoBehaviour
{
    [Header("UI")]
    public GameObject infoPanel;
    public Text infoText;
    public Text questText;

    [Header("GameObject")]
    public GameObject apple;
    public Transform applePoint;
    public GameObject platform1;
    public GameObject platform2;
    public GameObject effect1;
    public GameObject effect2;
    public GameObject mainCam;
    private GameObject player;
    private PlayerInput playerInput;
    public AudioClip waveSound;
    public AudioClip pushSound;
    public AudioClip gearSound;
    private AudioSource audioSource;
    private AudioSource soundtrack;

    [Header("Variables")]
    public int pulsanteQuest;
    public bool clip;
    public bool buttonPressed;
    public bool spawnApple;
    public float fadeTime = 1;
    // Start is called before the first frame update
    void Start()
    {
        soundtrack = GameObject.FindGameObjectWithTag("GameManager").GetComponentInChildren<AudioSource>();
        player = GameObject.FindGameObjectWithTag("Player");
        audioSource = this.GetComponent<AudioSource>();
        playerInput = player.GetComponent<PlayerInput>();
        pulsanteQuest = 0;
        effect1.SetActive(false);
        effect2.SetActive(false);
        infoPanel.SetActive(false);
        PlayerPrefs.SetInt("pulsanteSwamp", pulsanteQuest);
        clip = false;
        spawnApple = false;
        buttonPressed = false;
    }
    private void LateUpdate()
    {
        if (PlayerPrefs.GetInt("pulsanteSwamp") == 1)
        {
            questText.text = "Push the Red Botton";
        }
        if (PlayerPrefs.GetInt("pulsanteSwamp") == 2)
        {
            questText.text = "Quest Completed";
            questText.color = Color.green;
            questText.GetComponent<Shadow>().effectColor = Color.black;
        }
    }
    // Update is called once per frame
    void Update()
    {
        GameObject inter = GameObject.FindGameObjectWithTag("Inter");
        if(inter == null && spawnApple == false)
        {
            StartCoroutine(AppleSpawn());
        }
        
        if (clip == true)
        {
            StartCoroutine(StartClipQuest());
        }

        if (buttonPressed == true)
        {
            StartCoroutine(StartClip2Quest());
        }
    }
    IEnumerator AppleSpawn()
    {
        spawnApple = true;
        yield return new WaitForSeconds(3);
        Instantiate(apple, applePoint);
        yield return new WaitForSeconds(3);
        spawnApple = false;
    }
    public void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player" && clip == false)
        {
            playerInput.StopMovement();
            clip = true;
        }
    }
    IEnumerator StartClipQuest()
    {
        this.gameObject.GetComponent<BoxCollider>().enabled = false;
        FadeSound();
        clip = false;
        playerInput.enabled = false;
        yield return new WaitForSeconds(1);
        mainCam.GetComponent<Animator>().SetBool("cam1", true);
        yield return new WaitForSeconds(1.5f);
        audioSource.PlayOneShot(waveSound, 1f);
        platform1.GetComponent<Animator>().SetBool("up", true);
        effect1.SetActive(true);
        effect2.SetActive(true);
        platform2.GetComponent<Animator>().SetBool("up", true);
        yield return new WaitForSeconds(6);
       // audioSource.volume = Mathf.Lerp(audioSource.volume, 0, 2);
        mainCam.GetComponent<Animator>().SetBool("cam2", true);
        yield return new WaitForSeconds(3);
        mainCam.GetComponent<Animator>().SetBool("cam2", false);
        yield return new WaitForSeconds(3);
        mainCam.GetComponent<Animator>().SetBool("cam1", false);
        yield return new WaitForSeconds(2);
        playerInput.enabled = true;
        playerInput.PlayMovement();
        PlayerPrefs.SetInt("pulsanteSwamp", 1);
        soundtrack.volume = 1;
    }

    IEnumerator StartClip2Quest()
    {
        buttonPressed = false;
        audioSource.PlayOneShot(pushSound, 0.5f);
        playerInput.enabled = false;
        mainCam.GetComponent<Animator>().SetBool("cam1", true);
        yield return new WaitForSeconds(2);
        audioSource.PlayOneShot(gearSound, 1f);
        platform1.GetComponent<Animator>().SetTrigger("rotate");
        effect1.SetActive(true);
        yield return new WaitForSeconds(5);
        audioSource.volume = Mathf.Lerp(audioSource.volume, 0, 1);
        mainCam.GetComponent<Animator>().SetBool("cam1", false);
        yield return new WaitForSeconds(1);
        playerInput.enabled = true;
    }

    public void FadeSound()
    {
        if (fadeTime == 0)
        {
            soundtrack.volume = 0;
            return;
        }
        StartCoroutine(_FadeSound());
    }

    IEnumerator _FadeSound()
    {
        float t = fadeTime;
        while (t > 0)
        {
            yield return null;
            t -= Time.deltaTime;
            soundtrack.volume = t / fadeTime;
        }
        yield break;
    }
}
