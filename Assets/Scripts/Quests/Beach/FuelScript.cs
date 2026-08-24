using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FuelScript : MonoBehaviour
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
        anim.SetTrigger("collect");
        GetComponent<SphereCollider>().enabled = false;
        Text info = infoPanel.GetComponentInChildren<Text>();
        info.text = "You found the fuel!";
        PlayerPrefs.SetInt("boatQuest", 1);
        source.PlayOneShot(sound, 0.7f);
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(false);
        Destroy(gameObject);
    }
}
