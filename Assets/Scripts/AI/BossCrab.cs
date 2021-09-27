using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Cinemachine;

public class BossCrab : MonoBehaviour
{
    PlayerInput playerInput;
    SimpleCameraShakeInCinemachine simpleCameraShake;

    private Animator anim;

    [Header("GameObjects")]
    public GameObject crab;
    public GameObject wall;
    public Transform attackPoint;
    public Transform point1, point2;
    public ParticleSystem flashDx, flashSx;
    public GameObject magicCircle1, magicCircle2;
    private GameObject player;
    public GameObject fire;
    public GameObject fire2;
    public GameObject fire3;
    public GameObject deathEffect;
    public GameObject mainCam;
    public GameObject enemyPanel;

    [Header("Variables")]
    public bool attackBool;
    public bool evokeBool;
    public bool killed;
    private bool contactParticle;
    public float timeToAttack;
    public float timeToRest;
    public float timeToEvoke;
    public float currentTimeToRest;
    public float currentTimeToEvoke;
    public float dissolveSpeed;

    [Header("EnemySetting")]
    public float life;
    public float currentLife;
    public string state;
    public Image lifeBar;

    [Header("Sound")]
    private AudioSource audioSource;
    public AudioClip fireSound;
    public AudioClip deathSound;
    public AudioClip growlSound;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        simpleCameraShake = GameObject.FindGameObjectWithTag("GameManager").GetComponentInChildren<SimpleCameraShakeInCinemachine>();
        playerInput = player.GetComponent<PlayerInput>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        Vanish();
        currentLife = 3;
        life = currentLife;
        currentTimeToRest = timeToRest;
        currentTimeToEvoke = timeToEvoke;
        attackBool = false;
        evokeBool = false;
        killed = false;
        contactParticle = false;
        state = "idle";
        enemyPanel.SetActive(true);

    }

    // Update is called once per frame
    void Update()
    {
        if (killed == false)
        {
            Assolve();
            if (state == "idle")
            {
                LookPlayer();
                anim.SetBool("rest", false);
                if(currentTimeToEvoke <= 0)
                {
                    state = "evoke";
                }
                currentTimeToEvoke -= Time.deltaTime;
            }
            if(state == "evoke")
            {
                if (!evokeBool)
                {
                    StartCoroutine(Evoke());
                }
            }
            if(state == "attack")
            {
                LookPlayer();
                if (currentTimeToRest <= 0)
                {
                    StartCoroutine(Rest());
                }
                else
                {
                    currentTimeToRest -= Time.deltaTime;
                    if(killed == false)
                    {
                        if (attackBool == false && currentLife == 3)
                        {
                            StartCoroutine(Attack(1, 7));
                        }
                        else if (attackBool == false && currentLife == 2)
                        {
                            StartCoroutine(Attack(2, 5));
                        }
                        else if (attackBool == false && currentLife == 1)
                        {
                            StartCoroutine(Attack(3, 6));
                        }
                    }
                }
            }
        }
        else if(killed == true)
        {
            Dissolve();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Fire") || other.gameObject.CompareTag("Ice") || other.gameObject.CompareTag("Thunder"))
        {
            Destroy(other.gameObject);
            if (currentLife == 1)
                StartCoroutine(Death());
            else
                StartCoroutine(LoseLife());
        }
    }
    private void OnParticleCollision(GameObject other)
    {
        if (other.gameObject.CompareTag("Fire") || other.gameObject.CompareTag("Thunder"))
        {
            if (contactParticle == false)
            {
                StartCoroutine(Death());
                contactParticle = true;
            }
        }
    }
    public void LoseL(int vault)
    {
        currentLife = currentLife - vault;
        lifeBar.fillAmount = currentLife / life;
    }

    private void LookPlayer()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        Vector3 destination = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
        this.gameObject.transform.LookAt(destination);
    }
    IEnumerator Evoke()
    {
        evokeBool = true;
        anim.SetTrigger("evoke");
        audioSource.PlayOneShot(growlSound, 1f);
        yield return new WaitForSeconds(2f);
        magicCircle1.GetComponent<AudioSource>().Play();
        ParticleSystem[] parts = magicCircle1.GetComponentsInChildren<ParticleSystem>();
        foreach(ParticleSystem part in parts)
        {
            part.Play();
        }
        yield return new WaitForSeconds(0.5f);
        Instantiate(crab, point1.transform.position, point1.transform.rotation);
        yield return new WaitForSeconds(2f);
        anim.SetTrigger("evoke");
        audioSource.PlayOneShot(growlSound, 1f);
        magicCircle2.GetComponent<AudioSource>().Play();
        ParticleSystem[] parts2 = magicCircle2.GetComponentsInChildren<ParticleSystem>();
        foreach (ParticleSystem part1 in parts2)
        {
            part1.Play();
        }
        yield return new WaitForSeconds(0.5f);
        Instantiate(crab, point2.transform.position, point2.transform.rotation);
        currentTimeToEvoke = timeToEvoke;
        yield return new WaitForSeconds(5f);
        state = "attack";
        evokeBool = false;
    }

    IEnumerator Attack(int i, int t)
    {
        attackBool = true;
        yield return new WaitForSeconds(timeToAttack);
        if (i == 1)
        {
            anim.SetTrigger("attack");
            audioSource.PlayOneShot(fireSound, 1f);
            Instantiate(fire, attackPoint.position, attackPoint.rotation);
        }
        else if (i == 2)
        {
            anim.SetTrigger("attack");
            audioSource.PlayOneShot(fireSound, 1f);
            Instantiate(fire2, attackPoint.position, attackPoint.rotation);
        }
        else if (i == 3)
        {
            anim.SetTrigger("attack");
            audioSource.PlayOneShot(fireSound, 1f);
            Instantiate(fire3, attackPoint.position, attackPoint.rotation);
        }
        yield return new WaitForSeconds(t);
        attackBool = false;
    }
    IEnumerator Rest()
    {
        state = "rest";
        anim.SetBool("rest", true);
        yield return new WaitForSeconds(1f);
        wall.GetComponent<Animator>().SetBool("up", false);
        simpleCameraShake.ActiveShake();
        yield return new WaitForSeconds(2f);
        simpleCameraShake.DisactiveShake();
        if (wall.GetComponent<Animator>().GetBool("up") == false)
        {
            yield return new WaitForSeconds(10f);
            wall.GetComponent<Animator>().SetBool("up", true);
            simpleCameraShake.ActiveShake();
            yield return new WaitForSeconds(2f);
            simpleCameraShake.DisactiveShake();
            evokeBool = false;
        }
        yield return new WaitForSeconds(1.5f);
        currentTimeToRest = timeToRest;
        state = "idle";
    }

    IEnumerator Death()
    {
        mainCam.GetComponent<Animator>().SetBool("boss", true);
        wall.GetComponent<Animator>().SetBool("up", false);
        this.GetComponent<CapsuleCollider>().enabled = false;
        LoseL(1);
        state = "death";
        anim.SetTrigger("die");
        audioSource.PlayOneShot(deathSound, 1f);
        yield return new WaitForSeconds(1);
        killed = true;
        Instantiate(deathEffect, gameObject.transform.position, Quaternion.identity);
        audioSource.PlayOneShot(growlSound, 1f);
        playerInput.WinSound();
        yield return new WaitForSeconds(3f);
        mainCam.GetComponent<Animator>().SetBool("boss", false);
        enemyPanel.SetActive(false);
        wall.SetActive(false);
        yield return new WaitForSeconds(10f);
        Destroy(gameObject);
    }
    IEnumerator LoseLife()
    {
        mainCam.GetComponent<Animator>().SetBool("boss", true);
        LoseL(1);
        state = "hurt";
        anim.SetBool("rest", false);
        this.GetComponent<CapsuleCollider>().enabled = false;
        anim.SetTrigger("hurt");
        audioSource.PlayOneShot(growlSound, 1f);
        if (wall.GetComponent<Animator>().GetBool("up") == false)
        {
            yield return new WaitForSeconds(2);
            simpleCameraShake.ActiveShake();

            wall.GetComponent<Animator>().SetBool("up", true);
            yield return new WaitForSeconds(2);
            simpleCameraShake.DisactiveShake();
        }
        yield return new WaitForSeconds(1);
        mainCam.GetComponent<Animator>().SetBool("boss", false);
        state = "idle";
        evokeBool = false;
        currentTimeToEvoke = timeToEvoke;
        this.GetComponent<CapsuleCollider>().enabled = true;
    }

    private void Dissolve()
    {
        MeshRenderer[] meshs = this.gameObject.GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer mesh in meshs)
        {
            Material mate = mesh.GetComponent<MeshRenderer>().material;
            mate.SetFloat("_Cutoff", Mathf.MoveTowards(mate.GetFloat("_Cutoff"), 1f, dissolveSpeed * Time.deltaTime));
        }
    }
    private void Assolve()
    {
        MeshRenderer[] meshs = this.gameObject.GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer mesh in meshs)
        {
            Material mate = mesh.GetComponent<MeshRenderer>().material;
            mate.SetFloat("_Cutoff", Mathf.MoveTowards(mate.GetFloat("_Cutoff"), 0f, dissolveSpeed * Time.deltaTime));
        }
    }
    private void Vanish()
    {
        MeshRenderer[] meshs = this.gameObject.GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer mesh in meshs)
        {
            Material mate = mesh.GetComponent<MeshRenderer>().material;
            mate.SetFloat("_Cutoff", 1);
        }
    }

    public void FlashDx()
    {
        flashDx.Play();
        flashDx.gameObject.GetComponent<AudioSource>().Play();
    }
    public void FlashSx()
    {
        flashSx.Play();
        flashSx.gameObject.GetComponent<AudioSource>().Play();
    }
}
