using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallObject : MonoBehaviour
{
    private Animator anim;
    private bool animOn;
    private AudioSource effectSource;
    public AudioClip sound;
    public GameObject effect;
    // Start is called before the first frame update
    void Start()
    {
        anim = this.GetComponent<Animator>();
        effectSource = GameObject.FindGameObjectWithTag("Effect").GetComponent<AudioSource>();
    }
    private void OnTriggerEnter (Collider other)
    {
        if (other.gameObject.CompareTag("Player") && animOn == false)
        {
            anim.SetTrigger("fall");
            animOn= true;
            StartCoroutine(Animation());
        }
    }
    IEnumerator Animation()
    {
        yield return new WaitForSeconds(2f);
        animOn = false;
    }

    public void PlaySound()
    {
        effectSource.PlayOneShot(sound, 1f);
        Instantiate(effect, this.transform.position, Quaternion.identity);
    }
}
