using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Crab : MonoBehaviour
{
    [Header("Audio")]
    private AudioSource audioSource;
    public AudioClip attack1Sound;
    public AudioClip attack2Sound;
    public AudioClip dieSound;

    [Header("GameObject")]
    public GameObject chelaDx;
    public GameObject chelaSx;
    public GameObject sand;
    public GameObject trail1, trail2;
    public GameObject deathEffect;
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
    public bool freeze;
    private bool contactParticle;

    //Patroling
    public Vector3 walkPoint;
    bool walkPointSet;
    public float walkPointRange;
    private NavMeshHit navHit;
    //Attacking
    [SerializeField] private float timeBetweenAttacks;
    [SerializeField] private float timeBetweenPatrol;
    public float currentTime;
    bool alreadyAttacked;

    private NavMeshAgent agent;
    private Rigidbody rb;
    private Animator anim;
    private GameObject player;
    private PlayerInput playerInput;

    public LayerMask whatIsGround, whatIsPlayer;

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
        Vanish();
        player = GameObject.FindGameObjectWithTag("Player");
        playerInput = player.GetComponent<PlayerInput>();
        sand.SetActive(false);
        idle = false;
        contactParticle=false;
        death = false;
        currentTime = timeBetweenPatrol;
        DisableTrail();
    }

    // Update is called once per frame
    void Update()
    {
        if(death == true)
        {
            Dissolve();
        }
        else if(death == false && freeze == false)
        {
            Assolve();
            //Check for sight and attack range
            playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
            playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);
            if (idle == false)
            {
                if (!playerInSightRange && !playerInAttackRange) Patroling();
                if (playerInSightRange && !playerInAttackRange) ChasePlayer();
                if (playerInSightRange && playerInAttackRange) AttackPlayer();
            }
            else if (idle == true)
            {
                anim.SetBool("idle", true);
                Invoke(nameof(ResetIdle), 5f);
            }
        }
        else if (freeze == true)
        {
            agent.speed = 0;
            Rigidbody rigi = GetComponent<Rigidbody>();
            rigi.constraints = RigidbodyConstraints.FreezeAll;
        }
    }

    private void Patroling()
    {
        if (!walkPointSet) SearchWalkPoint();

        if (walkPointSet)
        {
            anim.SetBool("idle", false);
            sand.SetActive(true);
            agent.SetDestination(navHit.position);

            currentTime -= Time.deltaTime;
        }


        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        //Walkpoint reached
        if (distanceToWalkPoint.magnitude < 1f || currentTime < 0)
        {
            walkPointSet = false;
            currentTime = timeBetweenPatrol;
        }
    }
   private void SearchWalkPoint()
    {
        // float randomZ = Random.Range(-walkPointRange, walkPointRange);
        // float randomX = Random.Range(-walkPointRange, walkPointRange);
        // walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        Vector3 randomPos = Random.insideUnitSphere * sightRange;
        NavMesh.SamplePosition(transform.position + randomPos, out navHit, 10f, NavMesh.AllAreas);

        if (Physics.Raycast(randomPos, -transform.up, 2f) && walkPointSet == false)
            StartCoroutine(WaitIdle());
    }
    IEnumerator WaitIdle()
    {
        anim.SetBool("idle", true);
        sand.SetActive(false);
        yield return new WaitForSeconds(3f);
        walkPointSet = true;
    }
    private void ChasePlayer()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        anim.SetBool("idle", false);
        Vector3 destination = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
        agent.SetDestination(destination);

       // transform.LookAt(player.transform.TransformPoint(Vector3.zero), Vector3.up);
    }
    private void AttackPlayer()
    {
        // Make  sure enemy doesn't move
        player = GameObject.FindGameObjectWithTag("Player");
        anim.SetBool("idle", false);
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

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }
    private void ResetIdle()
    {
        idle = false;
    }

    private void Attack()
    {
        int i = Random.Range(0, 2);
        switch (i)
        {
            case 0:
                anim.SetTrigger("attack1");
                audioSource.PlayOneShot(attack1Sound,1f);
                break;
            case 1:
                anim.SetTrigger("attack2");
                audioSource.PlayOneShot(attack2Sound,1f);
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
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Fire") || collision.gameObject.CompareTag("Thunder"))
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
        audioSource.PlayOneShot(dieSound, 1f);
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
            MeshRenderer[] meshs = GetComponentsInChildren<MeshRenderer>();
            foreach (MeshRenderer mesh in meshs)
            {
                mesh.material.color = Color.blue;
            }
        }
        else
        {
            MeshRenderer[] meshs = GetComponentsInChildren<MeshRenderer>();
            foreach (MeshRenderer mesh in meshs)
            {
                mesh.material.color = Color.white;
            }
        }
    }
    IEnumerator Colliders()
    {
        freeze = true;
        yield return new WaitForSeconds(3);
        freeze = false;
    }
    IEnumerator Die()
   {
        audioSource.PlayOneShot(dieSound, 1f);
        anim.SetTrigger("die");
        freeze = true;
        ColliderOff();
        yield return new WaitForSeconds(0.8f);
        death = true;
        yield return new WaitForSeconds(0.5f);
        Instantiate(deathEffect, this.gameObject.transform.position, Quaternion.identity);
        yield return new WaitForSeconds(1f);
        Destroy(this.gameObject);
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
    private void ColliderOff()
    {
        CapsuleCollider collider = GetComponent<CapsuleCollider>();
        collider.enabled = false;
        SphereCollider[] sphere = GetComponentsInChildren<SphereCollider>();
        foreach(SphereCollider sphereCollider in sphere)
        {
            sphereCollider.enabled = false;
        }
    }
}
