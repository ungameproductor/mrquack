using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AppearMeshRenderNearPlayer : MonoBehaviour
{
    private GameObject player;
    private MeshRenderer mesh;
    private float distance;
    private AudioSource audioSource;
    private bool effectOn;

    public GameObject effect;
    public AudioClip sound;

    public bool isEffect;
    public float distanceToEnable;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        audioSource = GameObject.FindGameObjectWithTag("Effect").GetComponent<AudioSource>();
        mesh = GetComponent<MeshRenderer>();
        effectOn = false;
    }

    void Update()
    {
        if (player.gameObject.activeInHierarchy)
        {
            distance = (player.transform.TransformPoint(Vector3.zero) - transform.TransformPoint(Vector3.zero)).magnitude;
            if (distance <= distanceToEnable)
            {
                mesh.enabled = true;
                if (isEffect && !effectOn)
                {
                    Instantiate(effect, transform.TransformPoint(Vector3.zero), transform.rotation);
                    audioSource.PlayOneShot(sound, 0.7f);
                    effectOn = true;
                }
            }
            else
            {
                mesh.enabled = false;
                if (isEffect && effectOn)
                {
                    Instantiate(effect, transform.TransformPoint(Vector3.zero), transform.rotation);
                    audioSource.PlayOneShot(sound, 0.7f);
                    effectOn = false;
                }
            }
        }
    }
}
