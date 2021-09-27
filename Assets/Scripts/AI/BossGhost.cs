using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Cinemachine;

public class BossGhost : MonoBehaviour
{
    PlayerInput playerInput;
    SimpleCameraShakeInCinemachine simpleCameraShake;

    private Animator anim;
    private Rigidbody rb;

    [Header("EnemySetting")]
    public float life;
    public float currentLife;
    public string state;

    [Header("Variables")]
    public float distanceToFollow;
    public float distanceToAttack;
    public float speed;
    public float distance;
    public bool attackBool;
    public bool attackBool2;
    public bool attackBool3;
    public bool killed;
    private bool contactParticle;

    [Header("GameObjects & Effects")]
    public Transform speelPoint;
    private GameObject player;
    public GameObject speelEffect;
    public GameObject fire;
    public GameObject fire2;
    public GameObject fire3;
    public GameObject deathEffect;
    public GameObject growlEffect;
    public GameObject mainCam;
    public GameObject enemyPanel;
    public GameObject glasses;
    public GameObject dustEffect;
    public GameObject bossCam;
    public Image lifeBar;

    [Header("Sound")]
    private AudioSource audioSource;
    public AudioClip fireSound;
    public AudioClip deathSound;
    public AudioClip growlSound;
    public AudioClip darkEnergySound;

    // Start is called before the first frame update
    void Start()
    {
        glasses.SetActive(false);
        player = GameObject.FindGameObjectWithTag("Player");
        simpleCameraShake = GameObject.FindGameObjectWithTag("GameManager").GetComponentInChildren<SimpleCameraShakeInCinemachine>();
        playerInput = player.GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        enemyPanel.SetActive(true);
        currentLife = 3;
        life = currentLife;
        attackBool = false;
        attackBool2 = false;
        attackBool3 = false;
        killed = false;
        contactParticle = false;
        state = "idle";
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (killed == false)
        {
            if(state == "idle")
            {
                if (mainCam.GetComponent<Animator>().GetBool("boss") == true)
                {
                    bossCam.GetComponent<Animator>().SetBool("zoom", false);
                    DontLookAtBoss();
                }

                distance = (player.transform.position - this.transform.position).magnitude;
                if (distance < distanceToFollow)
                {
                    this.transform.LookAt(player.transform.position);

                    if (attackBool == false)
                        Move();

                    if (distance < distanceToAttack && attackBool == false && currentLife == 3)
                    {
                        Attack();
                    }
                    else if (distance < distanceToAttack && attackBool2 == false && currentLife == 2)
                    {
                        Attack2();
                    }
                    else if (distance < distanceToAttack && attackBool3 == false && currentLife == 1)
                    {
                        Attack3();
                    }
                }
                else if (distance >= distanceToFollow)
                {
                    this.transform.LookAt(player.transform.position);
                }
            }
            if (state == "hurt")
            {
                this.transform.LookAt(player.transform.position);
                if (mainCam.GetComponent<Animator>().GetBool("boss") == true)
                {
                    LookAtBoss();
                }
            }
        }

    }
    private void Move()
    {
        this.transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
    private void Attack()
    {
        attackBool = true;
        anim.SetTrigger("fire");
    }
    private void Attack2()
    {
        attackBool2 = true;
        anim.SetTrigger("fire");
    }
    private void Attack3()
    {
        attackBool3 = true;
        anim.SetTrigger("fire");
    }
    public void Fire()
    {
        StartCoroutine(AttackFire());
    }
    IEnumerator AttackFire()
    {
        Instantiate(speelEffect, speelPoint.transform.position, Quaternion.identity);
        audioSource.PlayOneShot(fireSound, 1f);
        yield return new WaitForSeconds(1);
        ChangeFire();
        yield return new WaitForSeconds(5);
        attackBool = false;
        attackBool2 = false;
        attackBool3 = false;
    }

    public void ChangeFire()
    {
        if(attackBool)
            Instantiate(fire, speelPoint.transform.position, Quaternion.identity);
        else if (attackBool2)
            Instantiate(fire2, speelPoint.transform.position, Quaternion.identity);
        else if (attackBool3)
            Instantiate(fire3, speelPoint.transform.position, Quaternion.identity);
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
    IEnumerator Death()
    {
        this.GetComponent<SphereCollider>().enabled = false;
        LoseL(1);
        killed = true;
        state = "death";
        anim.SetTrigger("die");
        audioSource.pitch = 2;
        audioSource.PlayOneShot(deathSound, 1f);
        yield return new WaitForSeconds(1);
        Instantiate(deathEffect, gameObject.transform.position, Quaternion.identity);
        audioSource.PlayOneShot(darkEnergySound, 1f);
        playerInput.WinSound();
        yield return new WaitForSeconds(3f);
        GhostKilled();
        mainCam.GetComponent<Animator>().SetBool("boss", false);
        enemyPanel.SetActive(false);
        glasses.SetActive(true);
        Instantiate(dustEffect, glasses.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
    IEnumerator LoseLife()
    {
        LoseL(1);
        state = "hurt";
        this.GetComponent<SphereCollider>().enabled = false;
        anim.SetTrigger("hurt");
        yield return new WaitForSeconds(1);
        Growl();
        yield return new WaitForSeconds(5);
        simpleCameraShake.DisactiveShake();
        state = "idle";
        yield return new WaitForSeconds(1);
        this.GetComponent<SphereCollider>().enabled = true;
    }

    public void LoseL(int vault)
    {
        currentLife = currentLife - vault;
        lifeBar.fillAmount = currentLife / life;
    }
    public void Growl()
    {
        audioSource.PlayOneShot(growlSound, 1f);
        Instantiate(growlEffect, speelPoint.transform.position, Quaternion.identity);
        simpleCameraShake.ActiveShake();
    }
    public void GhostKilled()
    {
        PlayerPrefs.SetInt("ghostHouse", 3);
    }
    public void LookAtBoss()
    {
        CinemachineVirtualCamera cine = bossCam.GetComponent<CinemachineVirtualCamera>();
        cine.m_LookAt = this.gameObject.transform;
    }
    public void DontLookAtBoss()
    {
        CinemachineVirtualCamera cine = bossCam.GetComponent<CinemachineVirtualCamera>();
        cine.m_LookAt = null;
    }
}
