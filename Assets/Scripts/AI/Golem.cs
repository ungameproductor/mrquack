using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using Cinemachine;

public class Golem : MonoBehaviour
{

    [Header("EnemySetting")]
    public float life;
    public float currentLife;
    public string state;

    [Header("Variables")]
    public float sightRange, attackRange, magicRange;
    public float timeToMove;
    public bool playerInSightRange, playerInAttackRange, playerInMagicRange;
    public float speed;
    public float distance;
    public bool killed;
    private bool contactParticle;
    public float dissolveSpeed;
    private bool contact;

    [Header("GameObjects & Effects")]
    public Transform roarPoint,speelPoint,icePoint, camPoint, camDeathPoint;
    public GameObject iceEffect;
    public GameObject fire;
    public GameObject deathEffect;
    public GameObject growlEffect;
    public GameObject bossCam;
    public Image lifeBar;

    [Header("Sound")]
    public AudioClip growlCalmSound;
    public AudioClip deathSound;
    public AudioClip growlSound, growl1Sound;

    //Attacking
    [SerializeField] private float timeBetweenAttacks;
    [SerializeField] private float timeBetweenPatrol;
    public float currentTime;
    bool alreadyAttacked;
    public LayerMask whatIsGround, whatIsPlayer;

    private GameObject mainCam;
    private Animator anim;
    private AudioSource audioSource;
    private NavMeshAgent agent;
    private Rigidbody rb;
    private GameObject player;
    PlayerInput playerInput;
    GameManager gameManager;
    SimpleCameraShakeInCinemachine simpleCameraShake;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        simpleCameraShake = GameObject.FindGameObjectWithTag("GameManager").GetComponentInChildren<SimpleCameraShakeInCinemachine>();
        playerInput = player.GetComponent<PlayerInput>();
        mainCam = GameObject.FindGameObjectWithTag("MainCamera");
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();
        agent = GetComponent<NavMeshAgent>();
        currentLife = 3;
        life = currentLife;
        killed = false;
        contactParticle = false;
        state = "sit";
        anim.SetBool("die",false);
    }

    // Update is called once per frame
    void Update()
    {
        if (!killed)
        {
            HurtScript hurtScript = player.GetComponent<HurtScript>();
            if(hurtScript.isHurt == true)
            {
                anim.SetBool("walk", false);
                state = "freeze";
            }
            else
            {
                //Check for sight and attack range
                playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
                playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);
                playerInMagicRange = Physics.CheckSphere(transform.position, magicRange, whatIsPlayer);

                if (state == "stand")
                {
                    Assolve();
                    StartCoroutine(Evoke());
                }
                if (state == "idle")
                {
                    anim.SetBool("walk", false);
                    anim.SetBool("sit", false);
                    Invoke(nameof(ResetIdle), timeBetweenAttacks);
                }
                if (state == "walk")
                {
                    anim.SetBool("walk", true);
                    if (!playerInSightRange) state = "idle";
                    if (playerInSightRange && !playerInAttackRange) ChasePlayer();
                    if (playerInSightRange && playerInAttackRange) AttackPlayer();
                    else if (playerInSightRange && playerInMagicRange && currentLife == 2) Attack1Player();
                    else if (playerInSightRange && playerInMagicRange && currentLife < 2)
                    {
                        int i = Random.Range(0, 2);
                        switch (i)
                        {
                            case 0:
                                Attack1Player();
                                break;
                            case 1:
                                Attack2Player();
                                break;
                        }
                    }
                }
                if (state == "sit")
                {
                    anim.SetBool("sit", true);
                }
                if (state == "freeze")
                {
                    StopMovement();
                }
                if (state == "death")
                {
                    Dissolve();
                }
            }
        }
        else
        {
                Dissolve();
        }
    }
    private void ChasePlayer()
    {
        Vector3 destination = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
        agent.SetDestination(destination);
    }
    private void AttackPlayer()
    {
        // Make  sure enemy doesn't move
        player = GameObject.FindGameObjectWithTag("Player");
        Vector3 destination = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
        agent.SetDestination(destination);

        if (!alreadyAttacked)
        {
            // Attack code
            Attack();
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }
    private void Attack1Player()
    {
        GameObject head = GameObject.FindGameObjectWithTag("Head");
        speelPoint.LookAt(head.transform.TransformPoint(Vector3.zero));
        Vector3 target = new Vector3(head.transform.position.x, this.transform.position.y, head.transform.position.z);
        this.transform.LookAt(target);

        if (!alreadyAttacked)
        {
            Attack1();
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }
    private void Attack2Player()
    {
        GameObject head = GameObject.FindGameObjectWithTag("Head");
        speelPoint.LookAt(head.transform.TransformPoint(Vector3.zero));
        Vector3 target = new Vector3(head.transform.position.x, this.transform.position.y, head.transform.position.z);
        this.transform.LookAt(target);

        if (!alreadyAttacked)
        {
            Attack2();
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Fire") || other.gameObject.CompareTag("Thunder") && contact == false)
        {
            anim.SetTrigger("hurt");
            contact = true;
            Destroy(other.gameObject);
            if (currentLife == 1)
                StartCoroutine(Death());
            else
                StartCoroutine(LoseLife());
        }
        if (other.gameObject.CompareTag("Ice"))
        {
            Destroy(other.gameObject);
            StartCoroutine(Ice());
        }
        if (other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Colliders());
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
    IEnumerator Colliders()
    {
        StopMovement();
        yield return new WaitForSeconds(3);
        PlayMovement();
    }
    IEnumerator Evoke()
    {
        anim.SetBool("sit", false);
        yield return new WaitForSeconds(2f);
        state = "idle";
    }
    private void Attack()
    {
        state = "freeze";
        anim.SetTrigger("attack");
        audioSource.PlayOneShot(growlCalmSound, 1f);
        Invoke(nameof(ResetIdle), 3);
    }
    private void Attack1()
    {
        state = "freeze";
        anim.SetTrigger("magic2");
        audioSource.PlayOneShot(growl1Sound, 1f);
        Invoke(nameof(ResetIdle), 4);
    }
    private void Attack2()
    {
        state = "freeze";
        anim.SetTrigger("magic");
        audioSource.PlayOneShot(growlSound, 0.5f);
        Invoke(nameof(ResetIdle), 4);
    }
    private void ResetAttack()
    {
        alreadyAttacked = false;
    }
    private void ResetIdle()
    {
        PlayMovement();
        state = "walk";
    }
    IEnumerator Ice()
    {
        state = "freeze";
        FreezeColor();
        anim.speed = 0;
        Instantiate(iceEffect, icePoint.transform.TransformPoint(Vector3.zero), Quaternion.identity);
        audioSource.PlayOneShot(growlSound, 1f);
        yield return new WaitForSeconds(timeToMove);
        anim.speed = 1;
        state = "idle";
        FreezeColor();
        agent.speed = 1;
        Rigidbody rigi = GetComponent<Rigidbody>();
        rigi.constraints = RigidbodyConstraints.None;
    }
    IEnumerator LoseLife()
    {
        bossCam.transform.position = camPoint.transform.position;
        mainCam.GetComponent<Animator>().SetBool("boss",true);
        LoseL(1);
        state = "freeze";
        this.GetComponent<CapsuleCollider>().enabled = false;
        yield return new WaitForSeconds(2);
        Growl();
        yield return new WaitForSeconds(3);
        simpleCameraShake.DisactiveShake();
        mainCam.GetComponent<Animator>().SetBool("boss", false);
        yield return new WaitForSeconds(2);
        state = "idle";
        contact = false;
        PlayMovement();
        this.GetComponent<CapsuleCollider>().enabled = true;
    }
    IEnumerator Death()
    {
        audioSource.PlayOneShot(deathSound, 1f);
        bossCam.transform.position = camDeathPoint.transform.position;
        mainCam.GetComponent<Animator>().SetBool("boss", true);
        anim.SetBool("die",true);
        state = "sit";
        LoseL(1);
        DisablePS();
        yield return new WaitForSeconds(1.5f);
        killed = true;
        Instantiate(deathEffect, this.gameObject.transform.position, Quaternion.identity);
        state = "death";
        anim.SetTrigger("killed");
        yield return new WaitForSeconds(3f);
        mainCam.GetComponent<Animator>().SetBool("boss", false);
        yield return new WaitForSeconds(2f);
        Destroy(this.gameObject);
    }
    public void LoseL(int vault)
    {
        currentLife = currentLife - vault;
        lifeBar.fillAmount = currentLife / life;
    }
    public void Growl()
    {
        anim.SetTrigger("growl");
        audioSource.PlayOneShot(deathSound, 1f);
        Instantiate(growlEffect, roarPoint.transform.TransformPoint(Vector3.zero), Quaternion.identity);
        simpleCameraShake.ActiveShake();
    }

    private void StopMovement()
    {
        agent.speed = 0;
        Rigidbody rigi = GetComponent<Rigidbody>();
        rigi.constraints = RigidbodyConstraints.FreezeAll;
    }
    private void PlayMovement()
    {
        agent.speed = speed;
        Rigidbody rigi = GetComponent<Rigidbody>();
        rigi.constraints = RigidbodyConstraints.None;
    }
    private void FreezeColor()
    {
        if(state == "freeze")
        {
            SkinnedMeshRenderer[] meshs = GetComponentsInChildren<SkinnedMeshRenderer>();
            foreach(SkinnedMeshRenderer mesh in meshs)
            {
                mesh.material.color = Color.blue;
            }
        }
        else
        {
            SkinnedMeshRenderer[] meshs = GetComponentsInChildren<SkinnedMeshRenderer>();
            foreach (SkinnedMeshRenderer mesh in meshs)
            {
                mesh.material.color = Color.white;
            }
        }
    }
    private void Dissolve()
    {
        SkinnedMeshRenderer[] meshs = this.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
        foreach (SkinnedMeshRenderer mesh in meshs)
        {
            Material mate = mesh.GetComponent<SkinnedMeshRenderer>().material;
            mate.SetFloat("_Cutoff", Mathf.MoveTowards(mate.GetFloat("_Cutoff"), 1f, 0.5f * Time.deltaTime));
        }
    }
    private void Assolve()
    {
        SkinnedMeshRenderer[] meshs = this.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
        foreach (SkinnedMeshRenderer mesh in meshs)
        {
            Material mate = mesh.GetComponent<SkinnedMeshRenderer>().material;
            mate.SetFloat("_Cutoff", Mathf.MoveTowards(mate.GetFloat("_Cutoff"), 0f, dissolveSpeed * Time.deltaTime));
        }
    }
    private void DisablePS()
    {
        ParticleSystem[] parts = GetComponentsInChildren<ParticleSystem>();
        foreach (ParticleSystem part in parts)
        {
            part.Stop();
        }

        SphereCollider[] spheres = GetComponentsInChildren<SphereCollider>();
        foreach (SphereCollider sphere in spheres)
        {
            sphere.enabled = false;
        }
    }
}
