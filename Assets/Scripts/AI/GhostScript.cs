using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class GhostScript : MonoBehaviour
{
    PlayerInput playerInput;
    [Header("Variables")]
    public float distanceToFollow;
    public float distanceToAttack;
    public float speed;
    public float distance;
    public float timeToMove;
    public bool attackBool;
    public bool killed;
    public bool freeze;
    private bool contactParticle;

    public Transform speelPoint;
    private Animator anim;
    private Rigidbody rb;

    [Header("GameObjects & Effects")]
    private GameObject player;
    public GameObject speelEffect;
    public GameObject fire;
    public GameObject deathEffect;
    public GameObject iceEffect;

    [Header("Sound")]
    private AudioSource audioSource;
    public AudioClip fireSound;
    public AudioClip deathSound;
    public AudioClip darkEnergySound;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        playerInput = player.GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        attackBool = false;
        killed = false;
        contactParticle = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(killed == false && freeze == false)
        {
            distance = (player.transform.position - this.transform.position).magnitude;
            if (distance < distanceToFollow)
            {
                this.transform.LookAt(player.transform.position);

                if (attackBool == false)
                    Move();

                if (distance < distanceToAttack && attackBool == false)
                {
                    Attack();
                }
            }
            else if (distance >= distanceToFollow)
            {
                Vector3 direction = player.transform.position - transform.position;
                this.transform.Translate(direction * speed * Time.deltaTime);
            }
        }
        else if (freeze == true)
        {
            Rigidbody rigi = GetComponent<Rigidbody>();
            rigi.constraints = RigidbodyConstraints.FreezeAll;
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

    public void Fire()
    {
        if(attackBool == true)
        {
            StartCoroutine(AttackFire());
        }
    }
    IEnumerator AttackFire()
    {
        Instantiate(speelEffect, speelPoint.transform.position, Quaternion.identity);
        audioSource.PlayOneShot(fireSound, 1f);
        yield return new WaitForSeconds(1);
        Instantiate(fire, speelPoint.transform.position, Quaternion.identity);
        yield return new WaitForSeconds(5);
        attackBool = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Fire") || other.gameObject.CompareTag("Thunder"))
        {
            Destroy(other.gameObject);
            StartCoroutine(Death());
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
        freeze = true;
        yield return new WaitForSeconds(3);
        freeze = false;
    }
    IEnumerator Death()
    {
        killed = true;
        this.GetComponent<SphereCollider>().enabled = false;
        anim.SetTrigger("die");
        audioSource.pitch = 2;
        audioSource.PlayOneShot(deathSound, 1f);
        yield return new WaitForSeconds(1);
        Instantiate(deathEffect, gameObject.transform.position, Quaternion.identity);
        audioSource.PlayOneShot(darkEnergySound, 0.7f);
        yield return new WaitForSeconds(0.5f);
        GhostKilled();
        Destroy(gameObject);
    }

    IEnumerator Ice()
    {
        freeze = true;
        anim.speed = 0;
        Instantiate(iceEffect, this.gameObject.transform.position, Quaternion.identity);
        audioSource.PlayOneShot(deathSound, 1f);
        yield return new WaitForSeconds(timeToMove);
        anim.speed = 1;
        freeze = false;
        Rigidbody rigi = GetComponent<Rigidbody>();
        rigi.constraints = RigidbodyConstraints.None;
        rigi.constraints = RigidbodyConstraints.FreezePositionY;
    }

    public void GhostKilled()
    {
        if (PlayerPrefs.HasKey("ghostKilled"))
        {
            if (PlayerPrefs.GetInt("ghostKilled") == 6)
            {
                PlayerPrefs.SetInt("ghostKilled", PlayerPrefs.GetInt("ghostKilled") + 1);
                PlayerPrefs.SetInt("ghostHouse", 2);
            }
            else
            {
                PlayerPrefs.SetInt("ghostKilled", PlayerPrefs.GetInt("ghostKilled") + 1);
                PlayerPrefs.SetInt("ghostHouse", 1);
            }
        }
        else
        {
            PlayerPrefs.SetInt("ghostHouse", 1);
            PlayerPrefs.SetInt("ghostKilled", 1);
        }
    }
}
