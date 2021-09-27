using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fungus;
public class BarrelCollect : MonoBehaviour
{
    private Animator anim;
    private AudioSource audioSource;
    public AudioClip collect;

    public Flowchart bobFlowchart;

    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        audioSource = this.gameObject.GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            this.gameObject.GetComponent<SphereCollider>().enabled = false;
            StartCoroutine(CollectAndDestroy());
        }
    }
    IEnumerator CollectAndDestroy()
    {
        anim.SetTrigger("collect");
        audioSource.PlayOneShot(collect, 1f);
        ParticleSystem part = GetComponentInChildren<ParticleSystem>();
        part.Stop();
        int i = bobFlowchart.GetIntegerVariable("barrel") + 1;
        bobFlowchart.SetIntegerVariable("barrel", i);
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
