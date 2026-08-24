using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Glasses : MonoBehaviour
{
    public AudioClip sound;
    private Animator anim;
    private AudioSource source;
    private GameObject infoPanel;

    // Start is called before the first frame update
    void Start()
    {
        anim = this.GetComponent<Animator>();
        source = this.GetComponent<AudioSource>();
        infoPanel = GameObject.Find("InfoPanel");
        if (PlayerPrefs.GetInt("glasses") == 2 | PlayerPrefs.GetInt("glasses") == 3)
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
        PlayerPrefs.SetInt("glasses", 2);
        source.PlayOneShot(sound, 0.7f);
        anim.SetTrigger("collect");
        Text info = infoPanel.GetComponentInChildren<Text>();
        info.text = "You found Billy's glasses";
        GetComponent<SphereCollider>().enabled = false;
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(false);
        Destroy(gameObject);
    }
}
