using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Glove : MonoBehaviour
{
    public int powerID;
    private Animator anim;
    private AudioSource audioSource;
    public AudioClip clip;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = this.GetComponent<AudioSource>();
        anim = this.GetComponent<Animator>();
        ChangeGlove();
    }

    private void ChangeGlove()
    {
        MeshRenderer skinned = this.GetComponentInChildren<MeshRenderer>();
        ParticleSystem particle = this.GetComponentInChildren<ParticleSystem>();
        var col = particle.colorOverLifetime;
        Gradient grad = new Gradient();

        switch (powerID)
        {
            case 0:
                skinned.material.SetColor("_Color", Color.red);
                grad.SetKeys(new GradientColorKey[] { new GradientColorKey(Color.yellow, 0.0f), new GradientColorKey(Color.red, 0.5f), new GradientColorKey(Color.yellow, 1.0f) }, new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) });
                break;
            case 1:
                skinned.material.SetColor("_Color", Color.blue);
                grad.SetKeys(new GradientColorKey[] { new GradientColorKey(Color.blue, 0.0f), new GradientColorKey(Color.cyan, 0.5f), new GradientColorKey(Color.blue, 1.0f) }, new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) });
                break;
            case 2:
                skinned.material.SetColor("_Color", Color.green);
                grad.SetKeys(new GradientColorKey[] { new GradientColorKey(Color.green, 0.0f), new GradientColorKey(Color.black, 0.5f), new GradientColorKey(Color.green, 1.0f) }, new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) });
                break;
            case 3:
                skinned.material.SetColor("_Color", Color.yellow);
                grad.SetKeys(new GradientColorKey[] { new GradientColorKey(Color.yellow, 0.0f), new GradientColorKey(Color.black, 0.5f), new GradientColorKey(Color.yellow, 1.0f) }, new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) });
                break;
            case 4:
                skinned.material.SetColor("_Color", Color.magenta);
                grad.SetKeys(new GradientColorKey[] { new GradientColorKey(Color.magenta, 0.0f), new GradientColorKey(Color.blue, 0.5f), new GradientColorKey(Color.magenta, 1.0f) }, new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) });
                break;
        }
        col.color = grad;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(ChangePower());
        }
    }
    IEnumerator ChangePower()
    {
        PlayerPrefs.SetInt("Power", powerID);
        audioSource.PlayOneShot(clip, 1);
        anim.SetTrigger("collect");
        ParticleSystem par = this.GetComponentInChildren<ParticleSystem>();
        par.Stop();
        yield return new WaitForSeconds(1.5f);
        Destroy(this.gameObject);
    }
}
