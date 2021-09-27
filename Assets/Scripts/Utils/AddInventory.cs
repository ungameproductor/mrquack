using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddInventory : MonoBehaviour
{
    public int inventoryID; // se è 2 inventario aumenta a 20 se è 3 inventario aumenta a 30
    public float x, y, z; // angoli
    public AudioClip sound;
    private Animator anim;
    private AudioSource source;

    // Start is called before the first frame update
    void Start()
    {
        anim = this.GetComponent<Animator>();
        source = this.GetComponent<AudioSource>();
        if (PlayerPrefs.GetInt("inventory") >= inventoryID)
        {
            Destroy(this.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.Rotate(x, y, z, Space.Self);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Dead());
        }
    }
    IEnumerator Dead()
    {
        PlayerPrefs.SetInt("inventory", inventoryID);
        source.PlayOneShot(sound, 0.7f);
        anim.SetTrigger("collect");
        GetComponent<SphereCollider>().enabled = false;
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
