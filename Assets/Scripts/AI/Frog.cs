using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Frog : MonoBehaviour
{
    private GameObject player;
    PlayerInput playerInput;
    GameManager gameManager;

    [Header("Variables")]
    public float sightRange;
    public float attackRange;
    public float timeToMove;
    public bool playerInSightRange, playerInAttackRange;
    public float speed;
    public bool killed;
    private bool contactParticle;
    public float dissolveSpeed;
    private bool contact;
    public string state;
    [SerializeField] private float timeBetweenAttacks;

    [Header("Components")]
    private NavMeshAgent agent;
    private Animator anim;
    public Transform speelPoint, icePoint;

    [Header("Sound")]
    public AudioClip deathSound, growlSound, damageSound;
    private AudioSource audioSource;

    [Header("GameObjects")]
    public GameObject iceEffect;
    public GameObject deathEffect;

    bool alreadyAttacked;
    public LayerMask whatIsGround, whatIsPlayer;

    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        player = GameObject.FindGameObjectWithTag("Player");
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        playerInput = player.GetComponent<PlayerInput>();
        anim = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();
        agent = GetComponent<NavMeshAgent>();
        killed = false;
        contactParticle = false;
        state = "idle";
    }

    // Update is called once per frame
    void Update()
    {
        if (!killed)
        {
            HurtScript hurtScript = player.GetComponent<HurtScript>();
            if (hurtScript.isHurt == true)
            {
                anim.SetBool("freeze", true);
                state = "wait";
                Invoke(nameof(ResetIdle), 7f);
            }
            else
            {
                if(state != "wait")
                {
                    //Check for sight and attack range
                    playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
                    playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);
                    if (state != "death" && state != "freeze")
                    {
                        if (!playerInSightRange) state = "idle";
                        if (playerInSightRange && !playerInAttackRange) state = "search";
                        if (playerInSightRange && playerInAttackRange) state = "attack";
                    }

                    if (state == "idle")
                    {
                        anim.speed = 1;
                        agent.speed = 0;
                        anim.SetFloat("speed", agent.speed);
                        anim.SetBool("freeze", true);
                    }
                    if (state == "search")
                    {
                        anim.speed = 1;
                        agent.speed = 3.5f;
                        anim.SetFloat("speed", agent.speed);
                        anim.SetBool("freeze", false);
                        ChasePlayer();
                    }
                    if (state == "attack")
                    {
                        anim.SetBool("freeze", false);
                        agent.transform.LookAt(new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z));
                        if (!alreadyAttacked)
                        {
                            anim.SetTrigger("attack");
                            alreadyAttacked = true;
                            Invoke(nameof(ResetAttack), timeBetweenAttacks);
                        }
                    }
                    if (state == "freeze")
                    {
                        anim.speed = 0;
                        agent.speed = 0;
                        anim.SetFloat("speed", agent.speed);
                    }
                }
            }
        }
        else
        {
            if (state == "death")
            {
                agent.speed = 0;
                Dissolve();
            }
        }
    }
    private void ChasePlayer()
    {
        Vector3 destination = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
        agent.SetDestination(destination);
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }
    private void ResetIdle()
    {
        state = "idle";
    }
    IEnumerator Ice()
    {
        state = "freeze";
        FreezeColor();
        Instantiate(iceEffect, icePoint.transform.TransformPoint(Vector3.zero), Quaternion.identity);
        audioSource.PlayOneShot(damageSound, 1f);
        yield return new WaitForSeconds(timeToMove);
        state = null;
        FreezeColor();
        agent.speed = 3.5f;
        anim.speed = 1;
        Rigidbody rigi = GetComponent<Rigidbody>();
        rigi.constraints = RigidbodyConstraints.None;
    }
    private void FreezeColor()
    {
        if (state == "freeze")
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
    private void Dissolve()
    {
        SkinnedMeshRenderer[] meshs = this.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
        foreach (SkinnedMeshRenderer mesh in meshs)
        {
            Material mate = mesh.GetComponent<SkinnedMeshRenderer>().material;
            mate.SetFloat("_Cutoff", Mathf.MoveTowards(mate.GetFloat("_Cutoff"), 1f, dissolveSpeed * Time.deltaTime));
        }
    }
    IEnumerator Colliders()
    {
        StopMovement();
        yield return new WaitForSeconds(5f);
        PlayMovement();
    }
    private void StopMovement()
    {
        agent.speed = 0;
        Rigidbody rigi = GetComponent<Rigidbody>();
        rigi.constraints = RigidbodyConstraints.FreezeAll;
    }
    private void PlayMovement()
    {
        agent.speed = 3.5f;
        Rigidbody rigi = GetComponent<Rigidbody>();
        rigi.constraints = RigidbodyConstraints.None;
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Fire") || other.gameObject.CompareTag("Thunder") && contact == false)
        {
            StartCoroutine(Death());
            contact = true;
            Destroy(other.gameObject);
        }
        if (other.gameObject.CompareTag("Ice") && contact == false)
        {
            Destroy(other.gameObject);
            StartCoroutine(Ice());
        }
        if (other.gameObject.CompareTag("Player") && contact == false)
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
    IEnumerator Death()
    {
        state = "death";
        anim.SetTrigger("killed");
        audioSource.PlayOneShot(deathSound, 1f);
        Instantiate(deathEffect, icePoint.transform.position, Quaternion.identity);
        killed = true;
        yield return new WaitForSeconds(3.5f);
        Destroy(this.gameObject);
    }
}
