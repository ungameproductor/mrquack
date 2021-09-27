using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Snowman : MonoBehaviour
{
    [Header("Component")]
    private Animator anim;
    private AudioSource audioSource;
    public AudioClip idleSound, attackSound, deathSound;
    private Rigidbody rb;
    public GameObject attackPoint;
    public GameObject snowball;
    public GameObject deathEffect;

    [Header("Variables")]
    public int timeToAttack;
    public bool wakeBool;
    public bool attackBool;
    private GameObject player;
    private HurtScript hurtScript;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        hurtScript = player.GetComponent<HurtScript>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
        audioSource.Stop();
    }

    // Update is called once per frame
    void Update()
    {
        if (wakeBool)
        {
            GameObject target = GameObject.FindGameObjectWithTag("Player"); 
            transform.parent.LookAt(target.transform.position);

            if (!attackBool && hurtScript.isHurt == false)
            {
                anim.SetTrigger("attack");
                attackBool = true;
                StartCoroutine(WaitAttack());
            }
        }
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Fire") || other.gameObject.CompareTag("Thunder"))
        {
            StartCoroutine(Death());
        }
    }
    private void OnParticleCollision(GameObject other)
    {
        if (other.gameObject.CompareTag("Fire") || other.gameObject.CompareTag("Thunder"))
        {
            StartCoroutine(Death());
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player") && wakeBool == false)
        {
            wakeBool = true;
            anim.SetTrigger("wake");
            audioSource.Play();
            anim.speed = 1;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            wakeBool = false;
            audioSource.Stop();
            anim.speed = 0;
        }
    }
    IEnumerator WaitAttack()
    {
        yield return new WaitForSeconds(timeToAttack);
        attackBool = false;
    }
    IEnumerator Death()
    {
        wakeBool = false;
        anim.speed = 0;
        audioSource.PlayOneShot(deathSound, 1f);
        yield return new WaitForSeconds(0.5f);
        Instantiate(deathEffect, transform.TransformPoint(Vector3.zero), Quaternion.identity);
        yield return new WaitForSeconds(0.1f);
        Destroy(this.gameObject);
    }
    public void Attack()
    {
        audioSource.PlayOneShot(attackSound, 1f);
        Instantiate(snowball, attackPoint.transform.position, attackPoint.transform.rotation);
    }
}
