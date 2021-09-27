using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarrierThorn : MonoBehaviour
{
    public GameObject ps;

    public void Dust()
    {
        ParticleSystem[] particle = ps.GetComponentsInChildren<ParticleSystem>();
        foreach (ParticleSystem part in particle)
        {
            part.Play();
        }
    }
}
