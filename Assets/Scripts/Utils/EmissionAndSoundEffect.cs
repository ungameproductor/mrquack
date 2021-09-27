using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EmissionAndSoundEffect : MonoBehaviour
{
    private ParticleSystem ps;
    private AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        ps = GetComponentInChildren<ParticleSystem>();
        audioSource = GetComponent<AudioSource>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            EnableLux();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            DisableLux();
        }
    }
    private void EnableLux()
    {
        MeshRenderer mesh = GetComponent<MeshRenderer>();
        Material mate = mesh.material;
        mate.EnableKeyword("_EMISSION");
        ps.Play();
        audioSource.Play();
    }
    private void DisableLux()
    {
        MeshRenderer mesh = GetComponent<MeshRenderer>();
        Material mate = mesh.material;
        mate.DisableKeyword("_EMISSION");
    }
}
