using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    public GameObject fire;
    public GameObject explosion;
    private AudioSource audio;
    public float time;
    public bool contact;
    // Start is called before the first frame update
    void Start()
    {
        contact = false;
        audio = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && contact == false)
        {
            contact = true;
            StartCoroutine(Timer());
        }
    }
    IEnumerator Timer()
    {
        fire.SetActive(true);
        audio.Play();
        yield return new WaitForSeconds(time);
        Instantiate(explosion, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
