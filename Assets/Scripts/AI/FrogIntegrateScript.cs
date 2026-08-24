using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrogIntegrateScript : MonoBehaviour
{
    private AudioSource audioSource;
    public AudioClip footstepSound1, footstepSound2, growlSound;
    public GameObject attackPoint;
    public GameObject attackEffect;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponentInParent<AudioSource>();
    }
    public void AttackEffect()
    {
        Instantiate(attackEffect, attackPoint.transform.TransformPoint(Vector3.zero), Quaternion.identity);
        audioSource.PlayOneShot(growlSound, 1f);
    }

    public void FootStepSound()
    {
        int i = Random.Range(0, 2);
        switch (i)
        {
            case 0:
                audioSource.PlayOneShot(footstepSound1, 1f);
                break;
            case 1:
                audioSource.PlayOneShot(footstepSound2, 1f);
                break;
        }
    }
}
