using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosiveFlower : MonoBehaviour
{
    [Header("Components")]
    private AudioSource audioSource;
    private ParticleSystem[] particleSystems;
    private Animator anim;
    public AudioClip chargeAudio,effectAudio;

    [Header("Var")]
    public bool collide;
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        particleSystems = GetComponentsInChildren<ParticleSystem>();
        anim = GetComponent<Animator>();
    }
    private void Start()
    {
        collide = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player" && collide == false)
        {
            anim.SetTrigger("attack");
            audioSource.PlayOneShot(chargeAudio, 1f);
            collide = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        collide = false;
    }
    public void Explosion()
    {
        foreach(ParticleSystem part in particleSystems)
        {
            part.Play();
        }
        audioSource.PlayOneShot(effectAudio, 1);
    }
}
