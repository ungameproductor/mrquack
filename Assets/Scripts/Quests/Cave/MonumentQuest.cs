using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MonumentQuest : MonoBehaviour
{
    [Header("Camera")]
    private GameObject TpCam;
    public GameObject monumentCam;

    [Header("GameObject")]
    private GameObject player;
    public GameObject sbarre;
    public GameObject icosfera;
    public GameObject vaso;
    public GameObject vaso2;
    private GameObject firefly;
    public ParticleSystem psIco;
    public GameObject fireEffectLeft;
    public GameObject fireEffectRight;
    public GameObject ornamenti;
    public GameObject flashEffect;

    [Header("UI")]
    public GameObject infoPanel;
    public Text infoText;

    [Header("Other and Variables")]
    private AudioSource audioSource;
    public AudioClip confirm;
    public AudioClip flameSound;
    public AudioClip sbarreSound;
    public bool interact;
    public int fly;

    private PlayerInput playerInput;
    private GameManager gameManager;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        TpCam = GameObject.FindGameObjectWithTag("MainCamera");
        playerInput = player.GetComponent<PlayerInput>();
        audioSource = GetComponent<AudioSource>();

        icosfera.GetComponent<Rotate>().enabled = false;
        psIco.Stop();
        fireEffectLeft.gameObject.SetActive(false);
        fireEffectRight.gameObject.SetActive(false);
        Material mate = ornamenti.GetComponent<MeshRenderer>().material;
        mate.DisableKeyword("_EMISSION");
        fly = 0;

        //CheckStatue();
    }

    private void LateUpdate()
    {
        if(fly == 1 && firefly != null)
        {
            firefly = GameObject.FindGameObjectWithTag("Firefly");
            Animator animFly = firefly.GetComponent<Animator>();
            animFly.SetBool("interact", false);
            firefly.GetComponent<Firefly>().enabled = false;
            firefly.transform.position = Vector3.MoveTowards(firefly.transform.TransformPoint(Vector3.zero), vaso.transform.TransformPoint(Vector3.zero), 6 * Time.deltaTime);
            firefly.transform.LookAt(vaso.transform.TransformPoint(Vector3.zero), Vector3.up);
        }
        if (fly == 3 && firefly != null)
        {
            firefly = GameObject.FindGameObjectWithTag("Firefly");
            Animator animFly = firefly.GetComponent<Animator>();
            animFly.SetBool("interact", false);
            firefly.GetComponent<Firefly>().enabled = false;
            firefly.transform.position = Vector3.MoveTowards(firefly.transform.TransformPoint(Vector3.zero), vaso2.transform.TransformPoint(Vector3.zero), 6 * Time.deltaTime);
            firefly.transform.LookAt(vaso2.transform.TransformPoint(Vector3.zero), Vector3.up);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        firefly = GameObject.FindGameObjectWithTag("Firefly");
        if (firefly != null)
        {
            if (other.gameObject.CompareTag("Player") && fly == 0 && interact == false)
            {
                StartCoroutine(SceneLeft());
            }
            else if (other.gameObject.CompareTag("Player") && fly == 2 && interact == false)
            {
                StartCoroutine(SceneRight());
            }
        }
        else if(other.gameObject.CompareTag("Player") && fly != 4 && interact == false)
        {
            interact = true;
            StartCoroutine(Info());
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            interact = false;
        }
    }

    IEnumerator SceneLeft()
    {
        interact = true;
        playerInput.StopMovement();
        yield return new WaitForSeconds(1f);
        TpCam.GetComponent<Animator>().SetBool("monument", true);
        yield return new WaitForSeconds(2f);
        monumentCam.GetComponent<Animator>().SetBool("left", true);
        yield return new WaitForSeconds(2f);
        fly = 1;
        yield return new WaitForSeconds(5f);
        Instantiate(flashEffect, firefly.transform.position, Quaternion.identity);
        Destroy(firefly);
        fireEffectLeft.gameObject.SetActive(true);
        yield return new WaitForSeconds(1f);
        infoPanel.SetActive(true);
        audioSource.PlayOneShot(confirm, 1f);
        infoText.text = "The fire feeds the monument";
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(false);
        monumentCam.GetComponent<Animator>().SetBool("left", false);
        yield return new WaitForSeconds(3f);
        TpCam.GetComponent<Animator>().SetBool("monument", false);
        yield return new WaitForSeconds(1f);
        fly = 2;
        playerInput.PlayMovement();
    }

    IEnumerator SceneRight()
    {
        interact = true;
        playerInput.StopMovement();
        yield return new WaitForSeconds(1f);
        TpCam.GetComponent<Animator>().SetBool("monument", true);
        yield return new WaitForSeconds(2f);
        monumentCam.GetComponent<Animator>().SetBool("right", true);
        yield return new WaitForSeconds(2f);
        fly = 3;
        yield return new WaitForSeconds(5f);
        Instantiate(flashEffect, firefly.transform.position, Quaternion.identity);
        Destroy(firefly);
        fireEffectRight.gameObject.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        infoPanel.SetActive(true);
        audioSource.PlayOneShot(confirm, 1f);
        infoText.text = "The monument is full of energy";
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(false);
        monumentCam.GetComponent<Animator>().SetBool("right", false);
        yield return new WaitForSeconds(2f);
        monumentCam.GetComponent<Animator>().SetBool("on", true);
        yield return new WaitForSeconds(1f);
        icosfera.GetComponent<Rotate>().enabled = true;
        psIco.Play();
        audioSource.PlayOneShot(flameSound,1f);
        Material mate = ornamenti.GetComponent<MeshRenderer>().material;
        mate.EnableKeyword("_EMISSION");
        yield return new WaitForSeconds(1f);
        sbarre.GetComponent<Animator>().SetTrigger("down");
        audioSource.PlayOneShot(sbarreSound, 1f);
        yield return new WaitForSeconds(1f);
        infoPanel.SetActive(true);
        audioSource.PlayOneShot(confirm, 1f);
        infoText.text = "The bars have gone down";
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(false);
        TpCam.GetComponent<Animator>().SetBool("monument", false);
        yield return new WaitForSeconds(1f);
        fly = 4;
        playerInput.PlayMovement();
    }
    IEnumerator Info()
    {
        infoPanel.SetActive(true);
        audioSource.PlayOneShot(confirm, 1f);
        infoText.text = "You need some light source";
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(false);
    }

    void CheckStatue()
    {
        PlayerPrefs.SetInt("statue", 0);
    }
}
