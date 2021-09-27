using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Fungus;

public class Skeleton : MonoBehaviour
{
    [Header("Audio")]
    public AudioClip attackSound;
    public AudioClip jumpSound;
    public AudioClip growlSound;
    public AudioClip rungrowlSound;
    public AudioClip dieSound;
    public AudioClip footstepSound1, footstepSound2;

    [Header("GameObject")]
    public GameObject sand;
    public GameObject sandImpact;
    public GameObject deathEffect;
    public GameObject trail1,trail2;
    public ParticleSystem pstrail1, pstrail2 , psFireSkel;
    public GameObject PS;
    public GameObject collider1, collider2;
    public GameObject iceEffect;

    [Header("Variables")]
    public float distance;
    public float speed;
    public float sightRange, attackRange;
    public float dissolveSpeed;
    public float timeToMove;
    public bool playerInSightRange, playerInAttackRange;
    public bool idle;
    public bool death;
    public bool wake;
    private bool contact;
    private bool contactParticle;
    public bool freeze;

    //Attacking
    [SerializeField] private float timeBetweenAttacks;
    [SerializeField] private float timeBetweenPatrol;
    public float currentTime;
    bool alreadyAttacked;
    public LayerMask whatIsGround, whatIsPlayer;

    private AudioSource audioSource;
    private NavMeshAgent agent;
    private Rigidbody rb;
    private Animator anim;
    private GameObject player;
    private PlayerInput playerInput;
    public Flowchart ghostFlowchart;
    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
    }

    // Start is called before the first frame update
    void Start()
    {
        PS.SetActive(false);
        pstrail1.Stop();
        pstrail2.Stop();
        DisableTrail();
        player = GameObject.FindGameObjectWithTag("Player");
        playerInput = player.GetComponent<PlayerInput>();
        GetComponent<CapsuleCollider>().enabled = false;
        DisableSand();
        idle = false;
        death = false;
        wake = false;
        contact = false;
        freeze = false;
        contactParticle = false;
        currentTime = timeBetweenPatrol;
    }

    // Update is called once per frame
    void Update()
    {
        if (death == true)
        {
            Dissolve();
        }
        else if (wake == true && contact == true && freeze == false)
        {
            //Check for sight and attack range
            playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
            playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);
            if (idle == false)
            {
                if (playerInSightRange && !playerInAttackRange) ChasePlayer();
                if (playerInSightRange && playerInAttackRange) AttackPlayer();
                if (!playerInSightRange && !playerInAttackRange) StandIdle();
            }
            else if (idle == true)
            {
                anim.SetBool("idle", true);
                Vector3 _pos = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                agent.SetDestination(_pos);
                Invoke(nameof(ResetIdle), 3f);
            }
        }
        else if (freeze == true)
        {
            agent.speed = 0;
            Rigidbody rigi = GetComponent<Rigidbody>();
            rigi.constraints = RigidbodyConstraints.FreezeAll;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (wake == false && other.gameObject.CompareTag("Player") && contact == false)
        {
            StartCoroutine(WakeZombie());
            contact = true;
        }
    }
    public void WakeUp()
    {
        wake = true;
        PS.SetActive(true);
    }

    IEnumerator WakeZombie()
    {
        anim.SetBool("wake", true);
        anim.SetBool("idle", true);
        audioSource.PlayOneShot(growlSound, 1f);
        EnableSand();
        yield return new WaitForSeconds(2f);
        DisableSand();
        anim.SetBool("idle", false);
    }
    private void ChasePlayer()
    {
        anim.SetBool("idle", false);
        Vector3 destination = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
        agent.SetDestination(destination);
    }
    private void AttackPlayer()
    {
        // Make  sure enemy doesn't move
        if(!idle)
        {
            player = GameObject.FindGameObjectWithTag("Player");
            anim.SetBool("idle", false);
            Vector3 destination = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
            Vector3 _pos = new Vector3(transform.position.x, transform.position.y, transform.position.z);
            agent.SetDestination(_pos);
        }

        if (!alreadyAttacked)
        {
            // Attack code
            Attack();
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    private void StandIdle()
    {
        idle = true;
    }
    private void Attack()
    {
        int i = Random.Range(0, 2);
        switch (i)
        {
            case 0:
                anim.SetTrigger("attack1");
                audioSource.PlayOneShot(jumpSound, 1f);
                idle = true;
                break;
            case 1:
                anim.SetTrigger("attack2");
                audioSource.PlayOneShot(attackSound, 1f);
                idle = true;
                break;
        }
    }
    private void ResetAttack()
    {
        alreadyAttacked = false;
    }
    private void ResetIdle()
    {
        idle = false;
    }

    private void OnCollisionEnter(UnityEngine.Collision collision)
    {
        if (collision.gameObject.CompareTag("Fire") || collision.gameObject.CompareTag("Thunder"))
        {
            StartCoroutine(Die());
        }
        if (collision.gameObject.CompareTag("Ice"))
        {
            Destroy(collision.gameObject);
            StartCoroutine(Ice());
        }
        if (collision.gameObject.CompareTag("Player"))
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
                StartCoroutine(Die());
                contactParticle = true;
            }
        }
    }
    IEnumerator Ice()
    {
        freeze = true;
        FreezeColor();
        anim.speed = 0;
        Instantiate(iceEffect, this.gameObject.transform.position, Quaternion.identity);
        audioSource.PlayOneShot(growlSound, 1f);
        yield return new WaitForSeconds(timeToMove);
        anim.speed = 1;
        freeze = false;
        FreezeColor();
        agent.speed = 1;
        Rigidbody rigi = GetComponent<Rigidbody>();
        rigi.constraints = RigidbodyConstraints.None;
    }
    private void FreezeColor()
    {
        if (freeze == true)
        {
            SkinnedMeshRenderer[] meshs = GetComponentsInChildren<SkinnedMeshRenderer>();
            foreach (SkinnedMeshRenderer mesh in meshs)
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
    IEnumerator Die()
    {
        ColliderOff();
        audioSource.PlayOneShot(dieSound, 1f);
        anim.SetTrigger("die");
        PS.SetActive(false);
        freeze = true;
        DisableCollider();
        yield return new WaitForSeconds(0.8f);
        death = true;
        yield return new WaitForSeconds(0.5f);
        Instantiate(deathEffect, this.gameObject.transform.position, Quaternion.identity);
        yield return new WaitForSeconds(2f);

        ghostFlowchart.SetIntegerVariable("skeleton", ghostFlowchart.GetIntegerVariable("skeleton") + 1);

        Destroy(this.gameObject);
    }
    IEnumerator Colliders()
    {
        freeze = true;
        DisableCollider();
        yield return new WaitForSeconds(3f);
        EnableCollider();
        freeze = false;
    }

    private void Dissolve()
    {
        SkinnedMeshRenderer[] meshs = this.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
        foreach (SkinnedMeshRenderer mesh in meshs)
        {
            Material mate = mesh.GetComponent<SkinnedMeshRenderer>().material;
            mate.SetFloat("_Cutoff", Mathf.MoveTowards(mate.GetFloat("_Cutoff"), 1f, dissolveSpeed * Time.deltaTime));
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

    public void FootStepSound()
    {
        int i = Random.Range(0, 2);
        switch (i)
        {
            case 0:
                audioSource.PlayOneShot(footstepSound1, 1f);
                break;
            case 1:
                audioSource.PlayOneShot(footstepSound2, 1f);
                break;
        }
    }
    public void DisableTrail()
    {
        trail1.SetActive(false);
        trail2.SetActive(false);
    }
    public void EnableTrail()
    {
        trail1.SetActive(true);
        trail2.SetActive(true);
        pstrail1.Play();
        pstrail2.Play();
    }

    public void FireSkeleton()
    {
        trail1.SetActive(true);
        trail2.SetActive(true);
        psFireSkel.Play();
    }
    public void EnableSand()
    {
        sand.SetActive(true);
    }
    public void DisableSand()
    {
        sand.SetActive(false);
    }
    public void DisableCollider()
    {
        collider1.SetActive(false);
        collider2.SetActive(false);
    }
    public void EnableCollider()
    {
        collider1.SetActive(true);
        collider2.SetActive(true);
    }
    public void Growl()
    {
        audioSource.PlayOneShot(growlSound, 1);
    }
    public void RunGrowl()
    {
        audioSource.PlayOneShot(rungrowlSound, 1);
    }
    public void Impact()
    {
        sandImpact.GetComponent<AudioSource>().Play();
        ParticleSystem[] parts = sandImpact.GetComponentsInChildren<ParticleSystem>();
        foreach(ParticleSystem particle in parts)
        {
            particle.Play();
        }
    }
    public void EnableCapsuleCollider()
    {
        GetComponent<CapsuleCollider>().enabled = true;
    }
    private void ColliderOff()
    {
        CapsuleCollider collider = GetComponent<CapsuleCollider>();
        collider.enabled = false;
        collider1.SetActive(false);
        collider2.SetActive(false);
    }
}
