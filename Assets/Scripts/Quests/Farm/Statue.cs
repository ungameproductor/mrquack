using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Statue : MonoBehaviour
{
    private GameObject player;
    private Animator anim;
    public AudioClip sound;
    public bool interact;

    [Header("UI")]
    public GameObject infoPanel;
    public Text infoText;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        anim = this.GetComponent<Animator>();
        interact = false;
        if (PlayerPrefs.GetInt("statue") == 4 | PlayerPrefs.GetInt("statue") == 5)
        {
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player") && interact == false )
        {
            interact = true;
            StartCoroutine(PickUp());
        }
    }
    IEnumerator PickUp()
    {
        InfoCollectStatue();
        anim.SetTrigger("collect");
        this.gameObject.GetComponent<SphereCollider>().enabled = false;
        ParticleSystem[] parts = this.GetComponentsInChildren<ParticleSystem>();
        foreach(ParticleSystem part in parts)
        {
            part.Stop();
        }
        yield return new WaitForSeconds(0.5f);
        CheckStatue();
        player.GetComponent<AudioSource>().PlayOneShot(sound, 0.7f);
        yield return new WaitForSeconds(1);
        infoPanel.SetActive(false);
        Destroy(gameObject);
    }
    private void InfoCollectStatue()
    {
        infoPanel.SetActive(true);
        if (PlayerPrefs.GetInt("statue") == 0)
        {
            infoText.text = "You found 1 statue";
            PlayerPrefs.SetInt("statue", 1);
        }
        else if (PlayerPrefs.GetInt("statue") == 1)
        {
            infoText.text = "You found 2 statue";
            PlayerPrefs.SetInt("statue", 2);
        }
        else if (PlayerPrefs.GetInt("statue") == 2)
        {
            infoText.text = "You found 3 statue";
            PlayerPrefs.SetInt("statue", 3);
        }
        else
            Destroy(gameObject);
    }
    public void CheckStatue()
    {
        if (PlayerPrefs.GetInt("statue") == 3)
            PlayerPrefs.SetInt("statue", 4);
        else if (PlayerPrefs.GetInt("statue") == 2)
            PlayerPrefs.SetInt("statue", 3);
        else if (PlayerPrefs.GetInt("statue") == 1)
            PlayerPrefs.SetInt("statue", 2);
        else
            PlayerPrefs.SetInt("statue", 1);
    }
}
