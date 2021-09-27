using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TribalPlatformVanish : MonoBehaviour
{
    private GameObject player;
    private MeshRenderer mesh;
    private ParticleSystem ps;

    [Header("Variables")]
    public float dissolveSpeed;
    public float assolveSpeed;
    public bool interact;

    [Header("Settings")]
    private AudioSource audioSource;
    public AudioClip effect;

    // Start is called before the first frame update
    void Start()
    {
        mesh = GetComponentInChildren<MeshRenderer>();
        audioSource = GetComponent<AudioSource>();
        ps = GetComponentInChildren<ParticleSystem>();
        player = GameObject.FindGameObjectWithTag("Player");
        interact = false;
    }

    private void LateUpdate()
    {
        if (interact == true)
        {
            StartCoroutine(Disappear());
        }
        else if (interact == false && mesh.material.GetFloat("_Cutoff") != 0)
        {
            StartCoroutine(Appear());
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && interact == false)
        {
            interact = true;
            audioSource.PlayOneShot(effect, 1f);
            ps.Play();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            interact = false;
        }
    }
    IEnumerator Disappear()
    {
        mesh.material.SetFloat("_Cutoff", Mathf.MoveTowards(mesh.material.GetFloat("_Cutoff"), 1f, dissolveSpeed * Time.deltaTime));
        yield return new WaitForSeconds(dissolveSpeed - 0.2f);
        MeshCollider collider = mesh.gameObject.GetComponent<MeshCollider>();
        collider.enabled = false;
    }
    IEnumerator Appear()
    {
        mesh.material.SetFloat("_Cutoff", Mathf.MoveTowards(mesh.material.GetFloat("_Cutoff"), 0f, assolveSpeed * Time.deltaTime));
        yield return new WaitForSeconds(assolveSpeed);
        MeshCollider collider = mesh.gameObject.GetComponent<MeshCollider>();
        collider.enabled = true;
    }
}
