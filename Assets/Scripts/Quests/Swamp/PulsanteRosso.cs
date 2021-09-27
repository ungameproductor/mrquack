using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PulsanteRosso : MonoBehaviour
{
    private SwampQuest swampQuest;
    public GameObject quest;
    private void Start()
    {
        swampQuest = quest.GetComponent<SwampQuest>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Fire")
        {
            swampQuest.buttonPressed = true;
            PlayerPrefs.SetInt("pulsanteSwamp", 2);
            this.GetComponent<BoxCollider>().enabled = false;
        }
    }
}
