using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Fungus;
public class Rubino : MonoBehaviour
{
    public AudioClip sound;
    private Animator anim;
    private AudioSource source;
    public GameObject infoPanel;

    public Flowchart kingStatueFlowchart;

    // Start is called before the first frame update
    void Start()
    {
        anim = this.GetComponent<Animator>();
        source = this.GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            infoPanel.SetActive(true);
            StartCoroutine(Dead());
        }
    }
    IEnumerator Dead()
    {
        PlayerPrefs.SetInt("rubino", 1);
        source.PlayOneShot(sound, 0.7f);
        anim.SetTrigger("collect");
        Text info = infoPanel.GetComponentInChildren<Text>();
        info.text = "You found the ruby";
        kingStatueFlowchart.SetBooleanVariable("rubino", true);
        GetComponent<SphereCollider>().enabled = false;
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(false);
        Destroy(gameObject);
    }
}
