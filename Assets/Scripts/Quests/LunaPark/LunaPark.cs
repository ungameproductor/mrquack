using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LunaPark : MonoBehaviour
{
    [Header("GameObject")]
    public GameObject obstacle;
    public GameObject catene;
    public GameObject lucchetto;
    public GameObject teschio;
    public GameObject fireworks;
    private GameObject player;
    public GameObject doorPoint;
    public GameObject soundtrack;
    public GameObject key;
    public GameObject key2;
    public GameObject effectKey;

    [Header("Giostre")]
    public GameObject giostraCircolare;
    public GameObject ruotaPanoramica;
    public GameObject poolEffect;

    [Header("Luci")]
    public GameObject lightsPanoramica;
    public GameObject lightsGiostra;
    public GameObject lightsGenerali;

    [Header("Camera")]
    public GameObject TpCamera;
    public GameObject SkullCamera;
    public GameObject TimelineCamera;
    public GameObject QuackCamera;
    public GameObject ParkCamera;

    [Header("Components")]
    private Animator anim;
    public ParticleSystem part1, part2, part3;

    [Header("Sound")]
    private AudioSource audioSource;
    public AudioClip infoSound;
    public AudioClip growlSound;
    public AudioClip fireSound;
    public AudioClip cateneSound;
    public AudioClip doorSound;
    public AudioClip fireworksSound;
    public AudioClip magic1Sound;
    public AudioClip magic2Sound;
    public AudioClip horrorSound;
    public AudioClip screamSound;
    public AudioClip teethSound;

    [Header("Variables")]
    public int lunaparkdoor;
    public float dissolveSpeed;
    public bool effect1;
    public bool effect2;

    [Header("UI")]
    public GameObject infoPanel;
    public Text infoText;
    public Text questText;

    PlayerInput playerInput;
    GameManager gameManager;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        playerInput = player.GetComponent<PlayerInput>();
        audioSource = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();
        lunaparkdoor = 0;

        infoPanel.SetActive(false);
        fireworks.SetActive(false);
        key.SetActive(false);
        key2.SetActive(false);
        effectKey.SetActive(false);

        LightsOff();
        ScriptOff();

        PlayerPrefs.SetInt("lunaparkdoor", lunaparkdoor);
        effect1 = false;
        effect2 = false;
    }

    private void LateUpdate()
    {
        if(PlayerPrefs.GetInt("lunaparkdoor") == 0)
        {
            questText.text = "Quest: ???";
        }
        if (PlayerPrefs.GetInt("lunaparkdoor") == 1)
        {
            questText.text = "Find the Lunapark's key";
        }
        if (PlayerPrefs.GetInt("lunaparkdoor") == 2)
        {
            questText.text = "Open the Lunapark's gate";
        }
        if (PlayerPrefs.GetInt("lunaparkdoor") == 3)
        {
            questText.text = "Quest Completed";
            questText.color = Color.green;
            questText.GetComponent<Shadow>().effectColor = Color.black;

            LightsOn();
            ScriptsOn();
        }
    }
    private void Update()
    {
        if(effect1 == true)
        {
            Material mate = catene.GetComponent<MeshRenderer>().material;
            mate.SetFloat("_Cutoff", Mathf.MoveTowards(mate.GetFloat("_Cutoff"), 1f, dissolveSpeed * Time.deltaTime));
            Material mate1 = teschio.GetComponent<MeshRenderer>().material;
            mate1.SetFloat("_Cutoff", Mathf.MoveTowards(mate1.GetFloat("_Cutoff"), 1f, dissolveSpeed * Time.deltaTime));
        }
        if(effect2 == true)
        {
            MeshRenderer[] meshs = lucchetto.GetComponentsInChildren<MeshRenderer>();
            foreach (MeshRenderer mesh in meshs)
            {
                mesh.material.SetFloat("_Cutoff", Mathf.MoveTowards(mesh.material.GetFloat("_Cutoff"), 1f, dissolveSpeed * Time.deltaTime));
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player") && PlayerPrefs.GetInt("lunaparkdoor") == 0)
        {
            playerInput.StopMovement();
            StartCoroutine(FirstTimeline());
        }
        if (other.gameObject.CompareTag("Player") && PlayerPrefs.GetInt("lunaparkdoor") == 2)
        {
            playerInput.StopMovement();
            StartCoroutine(SecondTimeline());
        }
    }

    IEnumerator FirstTimeline()
    {
        playerInput.enabled = false;
        soundtrack.GetComponent<AudioSource>().volume = 0.3f;
        gameManager.GetComponentInChildren<AudioSource>().Stop();
        yield return new WaitForSeconds(1);
        soundtrack.GetComponent<AudioSource>().PlayOneShot(horrorSound, 0.5f);
        Animator animCam = TpCamera.GetComponent<Animator>();
        animCam.SetBool("timeline", true);
        lunaparkdoor = 1;
        yield return new WaitForSeconds(2);
        TimelineCamera.GetComponent<Animator>().SetTrigger("go");
        yield return new WaitForSeconds(3);
        audioSource.PlayOneShot(screamSound, 0.7f);
        yield return new WaitForSeconds(1);
        player.GetComponent<Animator>().SetTrigger("scare");
        animCam.SetTrigger("quack");
        yield return new WaitForSeconds(1);
        QuackCamera.GetComponent<Animator>().SetTrigger("go");
        player.GetComponent<AudioSource>().PlayOneShot(teethSound, 0.7f);
        yield return new WaitForSeconds(4);
        animCam.SetTrigger("park");
        yield return new WaitForSeconds(4);
        animCam.SetTrigger("gate");
        yield return new WaitForSeconds(2);
        PlayerPrefs.SetInt("lunaparkdoor", lunaparkdoor);
        infoPanel.SetActive(true);
        infoText.text = "Find the Lunapark's key";
        audioSource.PlayOneShot(infoSound, 0.7f);
        yield return new WaitForSeconds(2);
        animCam.SetBool("timeline", false);
        soundtrack.GetComponent<AudioSource>().volume = 0.7f;
        infoPanel.SetActive(false);
        playerInput.enabled = true;
        key.SetActive(true);
        playerInput.PlayMovement();
        gameManager.GetComponentInChildren<AudioSource>().Play();
    }

    [System.Obsolete]
    IEnumerator SecondTimeline()
    {
        playerInput.enabled = false;
        soundtrack.GetComponent<AudioSource>().volume = 0.65f;
        gameManager.GetComponentInChildren<AudioSource>().Stop();
        yield return new WaitForSeconds(1);
        lunaparkdoor = 3;
        PlayerPrefs.SetInt("lunaparkdoor", lunaparkdoor);
        yield return new WaitForSeconds(1);
        Animator animCam = TpCamera.GetComponent<Animator>();
        animCam.SetBool("skull", true);
        audioSource.PlayOneShot(growlSound, 0.7f);
        yield return new WaitForSeconds(1);
        key2.SetActive(true);
        yield return new WaitForSeconds(2);
        effectKey.SetActive(true);
        key2.GetComponent<AudioSource>().PlayOneShot(magic1Sound, 0.7f);
        yield return new WaitForSeconds(2);
        key2.GetComponent<Animator>().SetTrigger("go");
        key2.GetComponent<AudioSource>().PlayOneShot(magic2Sound, 0.7f);
        SkullCamera.GetComponent<Animator>().SetTrigger("go");
        yield return new WaitForSeconds(1f);
        part1.enableEmission = false;
        audioSource.PlayOneShot(fireSound, 0.5f);
        yield return new WaitForSeconds(1f);
        part2.enableEmission = false;
        audioSource.PlayOneShot(fireSound, 0.5f);
        yield return new WaitForSeconds(1f);
        part3.enableEmission = false;
        audioSource.PlayOneShot(fireSound, 0.7f);
        yield return new WaitForSeconds(1);
        audioSource.PlayOneShot(cateneSound, 0.7f);
        effect1 = true;
        Destroy(key2.gameObject);
        yield return new WaitForSeconds(3);
        audioSource.PlayOneShot(cateneSound, 0.7f);
        effect1 = false;
        effect2 = true;
        audioSource.PlayOneShot(growlSound, 0.3f);
        yield return new WaitForSeconds(3);
        effect2 = false;
        anim.SetBool("open", true);
        audioSource.PlayOneShot(doorSound, 0.1f);
        SkullCamera.GetComponent<Animator>().SetTrigger("up");
        infoPanel.SetActive(true);
        infoText.text = "The door is open!";
        audioSource.PlayOneShot(infoSound, 0.7f);
        yield return new WaitForSeconds(0.5f);
        fireworks.SetActive(true);
        audioSource.PlayOneShot(fireworksSound, 0.8f);
        yield return new WaitForSeconds(3f);
        animCam.SetBool("skull", false);
        infoPanel.SetActive(false);
        yield return new WaitForSeconds(1f);
        playerInput.enabled = true;
        playerInput.PlayMovement();
        soundtrack.GetComponent<AudioSource>().volume = 1f;
        gameManager.GetComponentInChildren<AudioSource>().Play();
        yield return new WaitForSeconds(5f);
        fireworks.SetActive(false);
        audioSource.Stop();
        lunaparkdoor = 4;
        PlayerPrefs.SetInt("lunaparkdoor", lunaparkdoor);
    }

    public void LightsOn()
    {
        lightsGiostra.SetActive(true);
        poolEffect.SetActive(true);

        Light[] lights = lightsGenerali.GetComponentsInChildren<Light>();
        foreach (Light light in lights)
        {
            light.enabled = true;
        }

        ChangeColor[] changeColor = lightsPanoramica.GetComponentsInChildren<ChangeColor>();
        foreach (ChangeColor change in changeColor)
        {
            change.enabled = true;
        }
    }
    public void LightsOff()
    {
        lightsGiostra.SetActive(false);
        poolEffect.SetActive(false);

        Light[] lights = lightsGenerali.GetComponentsInChildren<Light>();
        foreach (Light light in lights)
        {
            light.enabled = false;
        }

        ChangeColor[] changeColor = lightsPanoramica.GetComponentsInChildren<ChangeColor>();
        foreach (ChangeColor change in changeColor)
        {
            change.enabled = false;
        }
    }
    public void ScriptsOn()
    {
        Rotate[] rotates = ruotaPanoramica.GetComponentsInChildren<Rotate>();
        foreach (Rotate rotate in rotates)
        {
            rotate.enabled = true;
        }

        Animator[] animators = lightsGiostra.GetComponentsInChildren<Animator>();
        foreach(Animator animator in animators)
        {
            animator.enabled = true;
        }
    }
    public void ScriptOff()
    {
        Rotate[] rotates = ruotaPanoramica.GetComponentsInChildren<Rotate>();
        foreach (Rotate rotate in rotates)
        {
            rotate.enabled = false;
        }

        Animator[] animators = lightsGiostra.GetComponentsInChildren<Animator>();
        foreach (Animator animator in animators)
        {
            animator.enabled = false;
        }
    }
}
