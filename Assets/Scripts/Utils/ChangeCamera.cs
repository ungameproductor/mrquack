using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeCamera : MonoBehaviour
{
    public GameObject mainCamera;
    private Animator anim;
    public string booleanVarMainCamera; // variabile booleana riferita al cambio della telecamera nell'Animator della main Camera.

    private void Start()
    {
        anim = mainCamera.GetComponent<Animator>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
            anim.SetBool(booleanVarMainCamera, true);
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
            anim.SetBool(booleanVarMainCamera, false);
    }
}
