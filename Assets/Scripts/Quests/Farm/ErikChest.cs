using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ErikChest : MonoBehaviour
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
        if(PlayerPrefs.GetInt("chest")==2 || PlayerPrefs.GetInt("chest") == 3)
        {
            Destroy(this.gameObject);
        }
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
        anim.SetTrigger("collect");
        Text info = infoPanel.GetComponentInChildren<Text>();
        info.text = "You found Erik's chest";
        PlayerPrefs.SetInt("chest", 2);
        source.PlayOneShot(sound, 0.7f);
        GetComponent<SphereCollider>().enabled = false;
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(false);
        Destroy(gameObject);
    }
}
