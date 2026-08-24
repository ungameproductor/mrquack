using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TribalPlatform : MonoBehaviour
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

    // Update is called once per frame
    void LateUpdate()
    {
        float distance = (player.transform.position - this.gameObject.transform.position).magnitude;
        if(distance <= 10 && mesh.material.GetFloat("_Cutoff") != 0)
        {
            mesh.material.SetFloat("_Cutoff", Mathf.MoveTowards(mesh.material.GetFloat("_Cutoff"), 0f, assolveSpeed * Time.deltaTime));
        }
        else if(distance > 10 && mesh.material.GetFloat("_Cutoff") != 1)
        {
            mesh.material.SetFloat("_Cutoff", Mathf.MoveTowards(mesh.material.GetFloat("_Cutoff"), 1f, dissolveSpeed * Time.deltaTime));
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player") && interact == false)
        {
            interact = true;
            audioSource.PlayOneShot(effect, 1f);
            ps.Play();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            interact = false;
        }
    }
}
