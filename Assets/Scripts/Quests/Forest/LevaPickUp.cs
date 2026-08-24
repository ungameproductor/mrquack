using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevaPickUp : MonoBehaviour
{
    public AudioClip collectSound;
    private Animator anim;
    private AudioSource source;
    // Start is called before the first frame update
    void Start()
    {
        anim = this.GetComponent<Animator>();
        source = this.GetComponent<AudioSource>();
    }
    private void Update()
    {
        this.transform.Rotate(0, 0, 4, Space.Self);
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(PickUp());
        }
    }
    IEnumerator PickUp()
    {
        source.PlayOneShot(collectSound, 0.7f);
        anim.SetTrigger("collect");
        GetComponent<SphereCollider>().enabled = false;
        PlayerPrefs.SetInt("leva", 2);
        yield return new WaitForSeconds(1.5f);
        Destroy(gameObject);
    }
}
