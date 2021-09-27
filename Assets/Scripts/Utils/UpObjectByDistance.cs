using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpObjectByDistance : MonoBehaviour
{
    private GameObject player;
    private Animator anim;
    private ParticleSystem[] pss;
    private AudioSource audioSource;

    public bool shake;
    public AudioClip clip, clip2;
    public string varName;
    private bool trigger;

    GameManager gameManager;
    SimpleCameraShakeInCinemachine simpleCameraShake;

    // Start is called before the first frame update
    void Awake()
    {
        anim = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player");
        pss = GetComponentsInChildren<ParticleSystem>();
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        audioSource = GetComponent<AudioSource>();
        if(shake==true)
            simpleCameraShake = gameManager.GetComponentInChildren<SimpleCameraShakeInCinemachine>();
    }

    private void Start()
    {
        trigger = false;
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player") && trigger == false)
        {
            StartCoroutine(ActiveCoroutine());
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(DeactiveCoroutine());
        }
    }
    IEnumerator ActiveCoroutine()
    {
        trigger = true;
        if(shake == true)
            simpleCameraShake.ActiveShake();
        PlayParticle();
        anim.SetBool(varName, true);
        audioSource.PlayOneShot(clip, 1f);
        yield return new WaitForSeconds(0.75f);
        if (shake == true)
            simpleCameraShake.DisactiveShake();
        yield return new WaitForSeconds(1f);
        StopParticle();
        if (shake == true)
            simpleCameraShake.DisactiveShake();

    }
    IEnumerator DeactiveCoroutine()
    {
        trigger = false;
        anim.SetBool(varName, false);
        PlayParticle();
        audioSource.PlayOneShot(clip2, 1f);
        yield return new WaitForSeconds(1.5f);
        StopParticle();
    }

    private void PlayParticle()
    {
        foreach( ParticleSystem ps in pss)
        {
            ps.Play();
        }
    }
    private void StopParticle()
    {
        foreach (ParticleSystem ps in pss)
        {
            ps.Stop();
        }
    }
}
