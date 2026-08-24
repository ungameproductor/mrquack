using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KeyLunapark : MonoBehaviour
{
    [Header("UI")]
    public GameObject infoPanel;
    public Text infoText;
    public AudioClip infoSound;
    private AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        infoPanel.SetActive(false);
        audioSource = GetComponent<AudioSource>();
    }

    public void OnTriggerEnter (Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Vanish());
        }
    }
    IEnumerator Vanish()
    {
        audioSource.PlayOneShot(infoSound, 0.7f);
        this.GetComponent<Animator>().SetTrigger("vanish");
        this.GetComponent<SphereCollider>().enabled = false;
        yield return new WaitForSeconds(1);
        infoPanel.SetActive(true);
        infoText.text = "you have found the key!";
        PlayerPrefs.SetInt("lunaparkdoor", 2);
        yield return new WaitForSeconds(1);
        Destroy(gameObject);
    }
}
