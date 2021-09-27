using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GateCrypt : MonoBehaviour
{
    [Header("Objects")]
    public ParticleSystem psSoul;
    public GameObject orb1, orb2, orb3, orb4;
    public GameObject enemy1, enemy2, enemy3, enemy4;
    public GameObject cryptEmission, fireEmission, iceEmission, windEmission, thunderEmission;
    public GameObject tpCam;
    public GameObject cryptCam;
    private Animator animTPCam;
    public GameObject crypt;
    private Animator animCrypt;
    public GameObject flashEffect;

    [Header("UI")]
    public GameObject infoPanel;
    public Text infoText;
    public Text questText;

    [Header("Variables")]
    public bool trigger;
    public int value;
    public bool orbTrigger;
    public Transform orbPos;

    public AudioClip clip, flashSound, emissionSound, quakeClip, graveSoundtrack, winSound;
    private AudioSource soundtrack;
    private Animator animCryptCam;
    private AudioSource audioSource;
    private GameObject player;
    private PlayerInput playerInput;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        audioSource = GetComponent<AudioSource>();
        playerInput = player.GetComponent<PlayerInput>();
        animTPCam = tpCam.GetComponent<Animator>();
        animCrypt = crypt.GetComponent<Animator>();
        animCryptCam = cryptCam.GetComponent<Animator>();
        soundtrack = GameObject.FindGameObjectWithTag("Soundtrack").GetComponent<AudioSource>();
        value = 0;
        orbTrigger = false;
        trigger = false;
        DisableOrbs();
        questText.text = "Quest: ???";
    }

    // Update is called once per frame
    void Update()
    {
        if (orb1.activeInHierarchy || orb2.activeInHierarchy || orb3.activeInHierarchy || orb4.activeInHierarchy && value != 0)
        {
            MoveOrb();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && trigger == false)
        {
            StartCoroutine(StartQuest());
        }
        else
        {
            if (other.gameObject.CompareTag("Player") && orb1.GetComponent<OrbGraveyard>().trigger == true && orbTrigger == false && orb1.activeInHierarchy)
            {
                value = orb1.GetComponent<OrbGraveyard>().value;
                StartCoroutine(OrbOnGate());
            }
            if (other.gameObject.CompareTag("Player") && orb2.GetComponent<OrbGraveyard>().trigger == true && orbTrigger == false && orb2.activeInHierarchy)
            {
                value = orb2.GetComponent<OrbGraveyard>().value;
                StartCoroutine(OrbOnGate());
            }
            if (other.gameObject.CompareTag("Player") && orb3.GetComponent<OrbGraveyard>().trigger == true && orbTrigger == false && orb3.activeInHierarchy)
            {
                value = orb3.GetComponent<OrbGraveyard>().value;
                StartCoroutine(OrbOnGate());
            }
            if (other.gameObject.CompareTag("Player") && orb4.GetComponent<OrbGraveyard>().trigger == true && orbTrigger == false && orb4.activeInHierarchy)
            {
                value = orb4.GetComponent<OrbGraveyard>().value;
                StartCoroutine(OrbOnGate());
            }
        }
    }
    IEnumerator StartQuest()
    {
        trigger = true;
        playerInput.StopMovement();
        yield return new WaitForSeconds(1f);
        animTPCam.SetBool("cryptCam", true);
        yield return new WaitForSeconds(1f);
        infoPanel.SetActive(true);
        audioSource.PlayOneShot(clip, 1f);
        infoText.text = "Find a way to open the door!";
        questText.text = "Quest: Find a way to open the crypt";
        enemy1.SetActive(true);
        orb1.SetActive(true);
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(false);
        animTPCam.SetBool("cryptCam", false);
        yield return new WaitForSeconds(1f);
        playerInput.PlayMovement();
    }
    IEnumerator OrbOnGate()
    {
        orbTrigger = true;
        playerInput.StopMovement();
        yield return new WaitForSeconds(1f);
        animTPCam.SetBool("cryptCam", true);
        yield return new WaitForSeconds(1f);
        infoPanel.SetActive(true);
        audioSource.PlayOneShot(clip, 1f);
        infoText.text = "The orb is attracted to the gate";
        yield return new WaitForSeconds(5f);
        infoPanel.SetActive(false);
        Flash();
        yield return new WaitForSeconds(1f);
        Emission();
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(true);
        audioSource.PlayOneShot(clip, 1f);
        if (value < 4)
        {
            infoText.text = "The portal lit up, find the other orbs";
            EnableOrbs();
        }
        else
        {
            animCrypt.SetTrigger("gate");
            animCryptCam.SetTrigger("gate");
            audioSource.PlayOneShot(quakeClip, 1f);
            yield return new WaitForSeconds(2f);
            infoText.text = "The portal is Open";
            QuestComplete();
            yield return new WaitForSeconds(2f);
            soundtrack.volume = 0.2f;
            audioSource.PlayOneShot(winSound, 1f);
            animCryptCam.SetBool("move", true);
            animCryptCam.speed = 0.8f;
            PlaySoul();
            yield return new WaitForSeconds(4f);
            animCryptCam.SetBool("move", false);
            soundtrack.volume = 0.8f;
            this.gameObject.GetComponent<BoxCollider>().enabled = false;
        }
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(false);
        value = 0;
        orbTrigger = false;
        animTPCam.SetBool("cryptCam", false);
        yield return new WaitForSeconds(1f);
        playerInput.PlayMovement();
    }
    private void DisableOrbs()
    {
        orb1.SetActive(false);
        orb2.SetActive(false);
        orb3.SetActive(false);
        orb4.SetActive(false);
        enemy1.SetActive(false);
        enemy2.SetActive(false);
        enemy3.SetActive(false);
        enemy4.SetActive(false);
    }
    private void EnableOrbs()
    {
        if(value == 1)
        {
            enemy2.SetActive(true);
            orb2.SetActive(true);
        }
        else if (value == 2)
        {
            enemy3.SetActive(true);
            orb3.SetActive(true);
        }
        else if (value == 3)
        {
            enemy4.SetActive(true);
            orb4.SetActive(true);
        }
    }

    public void PlaySoul()
    {
        if (psSoul.isStopped)
        {
            psSoul.Play();
            MeshRenderer mesh = cryptEmission.GetComponent<MeshRenderer>();
            Material mate = mesh.material;
            mate.EnableKeyword("_EMISSION");
        }
        else
        {
            psSoul.Stop();
            MeshRenderer mesh = cryptEmission.GetComponent<MeshRenderer>();
            Material mate = mesh.material;
            mate.DisableKeyword("_EMISSION");
        }
    }
    private void MoveOrb()
    {
        if(value == 1)
        {
            orb1.GetComponent<OrbGraveyard>().interactGate = true;
            orb1.transform.position = Vector3.MoveTowards(orb1.transform.TransformPoint(Vector3.zero), orbPos.transform.TransformPoint(Vector3.zero), 5f * Time.deltaTime);
            orb1.transform.LookAt(orbPos.transform.TransformPoint(Vector3.zero), Vector3.up);
        }
        else if (value == 2)
        {
            orb2.GetComponent<OrbGraveyard>().interactGate = true;
            orb2.transform.position = Vector3.MoveTowards(orb2.transform.TransformPoint(Vector3.zero), orbPos.transform.TransformPoint(Vector3.zero), 5f * Time.deltaTime);
            orb2.transform.LookAt(orbPos.transform.TransformPoint(Vector3.zero), Vector3.up);
        }
        else if (value == 3)
        {
            orb3.GetComponent<OrbGraveyard>().interactGate = true;
            orb3.transform.position = Vector3.MoveTowards(orb3.transform.TransformPoint(Vector3.zero), orbPos.transform.TransformPoint(Vector3.zero), 5f * Time.deltaTime);
            orb3.transform.LookAt(orbPos.transform.TransformPoint(Vector3.zero), Vector3.up);
        }
        else if (value == 4)
        {
            orb4.GetComponent<OrbGraveyard>().interactGate = true;
            orb4.transform.position = Vector3.MoveTowards(orb4.transform.TransformPoint(Vector3.zero), orbPos.transform.TransformPoint(Vector3.zero), 5f * Time.deltaTime);
            orb4.transform.LookAt(orbPos.transform.TransformPoint(Vector3.zero), Vector3.up);
        }
    }
    private void Flash()
    {
        audioSource.PlayOneShot(flashSound, 1f);
        if (value == 1)
        {
            Instantiate(flashEffect, orbPos.transform.position, Quaternion.identity);
            orb1.SetActive(false);
        }
        else if (value == 2)
        {
            Instantiate(flashEffect, orbPos.transform.position, Quaternion.identity);
            orb2.SetActive(false);
        }
        else if (value == 3)
        {
            Instantiate(flashEffect, orbPos.transform.position, Quaternion.identity);
            orb3.SetActive(false);
        }
        else if (value == 4)
        {
            Instantiate(flashEffect, orbPos.transform.position, Quaternion.identity);
            orb4.SetActive(false);
        }
    }
    private void Emission()
    {
        audioSource.PlayOneShot(emissionSound, 1f);
        if (value == 1)
        {
            MeshRenderer mesh = fireEmission.GetComponent<MeshRenderer>();
            Material mate = mesh.material;
            mate.EnableKeyword("_EMISSION");
            ParticleSystem part = fireEmission.GetComponentInChildren<ParticleSystem>();
            part.Play();
        }
        else if (value == 2)
        {
            MeshRenderer mesh = iceEmission.GetComponent<MeshRenderer>();
            Material mate = mesh.material;
            mate.EnableKeyword("_EMISSION");
            ParticleSystem part = iceEmission.GetComponentInChildren<ParticleSystem>();
            part.Play();
        }
        else if (value == 3)
        {
            MeshRenderer mesh = windEmission.GetComponent<MeshRenderer>();
            Material mate = mesh.material;
            mate.EnableKeyword("_EMISSION");
            ParticleSystem part = windEmission.GetComponentInChildren<ParticleSystem>();
            part.Play();
        }
        else if (value == 4)
        {
            MeshRenderer mesh = thunderEmission.GetComponent<MeshRenderer>();
            Material mate = mesh.material;
            mate.EnableKeyword("_EMISSION");
            ParticleSystem part = thunderEmission.GetComponentInChildren<ParticleSystem>();
            part.Play();
        }
    }
    public void QuestComplete()
    {
        questText.text = "Quest Completed".ToString();
        questText.color = Color.green;
        questText.GetComponent<Shadow>().effectColor = Color.black;
    }
}
