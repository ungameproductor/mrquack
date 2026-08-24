using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatingObject : MonoBehaviour
{
    private MeshRenderer mesh;
    private Material mate;
    private AudioSource audioSource;
    public AudioClip[] clips;
    public float speed;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        mesh = GetComponent<MeshRenderer>();
        mate = mesh.material;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            mate.SetFloat("_Speed", speed);
            RandomClip();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            mate.SetFloat("_Speed",0);
        }
    }

    public void RandomClip()
    {
        int n = Random.Range(1, clips.Length);
        audioSource.clip = clips[n];
        audioSource.PlayOneShot(audioSource.clip, 1f);
    }
}
