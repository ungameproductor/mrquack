using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GoldFlower : MonoBehaviour
{
    private GameObject player;
    private Animator anim;
    public AudioClip sound;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        anim = GetComponent<Animator>();
        if (PlayerPrefs.GetInt("goldflower") == 2 | PlayerPrefs.GetInt("goldflower") == 3)
        {
            Destroy(this.gameObject);
        }
    }

    // Update is called once per frame
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            StartCoroutine(PickUp());
        }
    }
    IEnumerator PickUp()
    {
        anim.SetTrigger("collect");
        this.GetComponent<MeshRenderer>().enabled = false;
        this.GetComponent<CapsuleCollider>().enabled = false;
        yield return new WaitForSeconds(0.5f);
        PlayerPrefs.SetInt("goldflower",2);
        player.GetComponent<AudioSource>().PlayOneShot(sound, 0.7f);
        yield return new WaitForSeconds(1);
        Destroy(gameObject);
    }
}
