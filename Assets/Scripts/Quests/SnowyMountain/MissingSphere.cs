using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class MissingSphere : MonoBehaviour
{
    public AudioClip sound;
    private Animator anim;
    private AudioSource source;
    public GameObject infoPanel;

    // Start is called before the first frame update
    void Start()
    {
        anim = this.GetComponent<Animator>();
        source = this.GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            infoPanel.SetActive(true);
            StartCoroutine(Dead());
        }
    }
    IEnumerator Dead()
    {
        PlayerPrefs.SetInt("snowyGate", 2);
        source.PlayOneShot(sound, 0.7f);
        anim.SetTrigger("collect");
        Text info = infoPanel.GetComponentInChildren<Text>();
        info.text = "You found Missing Sphere";
        GetComponent<SphereCollider>().enabled = false;
        ParticleSystem part = this.GetComponentInChildren<ParticleSystem>();
        part.Stop();
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(false);
        Destroy(gameObject);
    }
}
