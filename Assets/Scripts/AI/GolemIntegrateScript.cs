using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GolemIntegrateScript : MonoBehaviour
{
    public AudioClip footstepSound1, footstepSound2;
    public AudioSource audioSource;
    public GameObject fire,fire2;
    public GameObject speelPoint,icePoint,rockPoint;
    public GameObject trail;

    public void Magic()
    {
        Instantiate(fire, speelPoint.transform.TransformPoint(Vector3.zero), speelPoint.transform.rotation);
    }
    public void Magic2()
    {
        Instantiate(fire2, rockPoint.transform.TransformPoint(Vector3.zero), icePoint.transform.rotation);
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
    public void EnableTrail()
    {
        trail.SetActive(true);
    }
    public void DisableTrail()
    {
        trail.SetActive(false);
    }
}
